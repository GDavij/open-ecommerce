#!/usr/bin/env python3
"""Provision local, issuer-backed demonstration identities. Never use against production."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import urllib.error
import urllib.parse
import urllib.request

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--courier-id', required=True, help='Existing Shipping courier UUID assigned to the local Driver profile')
args = parser.parse_args()
import uuid
courier_id = str(uuid.UUID(args.courier_id))
root = Path(__file__).resolve().parents[2]
profiles = json.loads((root / 'docs/security/demo-profile-identities.json').read_text())
base = 'http://localhost:8085'
realm = 'openecommerce'
container = json.loads(subprocess.check_output(['podman', 'inspect', 'Core-Keycloak-0']))[0]
env = dict(v.split('=', 1) for v in container['Config']['Env'] if '=' in v)
username = env.get('KC_BOOTSTRAP_ADMIN_USERNAME', env.get('KEYCLOAK_ADMIN'))
password = env.get('KC_BOOTSTRAP_ADMIN_PASSWORD', env.get('KEYCLOAK_ADMIN_PASSWORD'))
if not username or not password:
    raise SystemExit('Local Keycloak bootstrap credentials are unavailable.')

def request(method, path, body=None, token=None, form=False):
    headers = {'Content-Type': 'application/x-www-form-urlencoded' if form else 'application/json'}
    if token: headers['Authorization'] = 'Bearer ' + token
    data = (urllib.parse.urlencode(body) if form else json.dumps(body)).encode() if body is not None else None
    req = urllib.request.Request(base + path, data=data, headers=headers, method=method)
    with urllib.request.urlopen(req, timeout=30) as response:
        raw = response.read()
        return json.loads(raw) if raw else None

token = request('POST', '/realms/master/protocol/openid-connect/token',
    {'grant_type':'password','client_id':'admin-cli','username':username,'password':password}, form=True)['access_token']
prefix = '/admin/realms/' + realm
# Managed attributes make the courier claim writable only by realm administrators.
user_profile = request('GET', prefix+'/users/profile', token=token)
attributes = user_profile.setdefault('attributes', [])
assignment = {'name':'courier_id','displayName':'Shipping courier identity','multivalued':False,
              'permissions':{'view':['admin'],'edit':['admin']},
              'validations':{'pattern':{'pattern':'^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$'}}}
attributes[:] = [v for v in attributes if v.get('name') != 'courier_id'] + [assignment]
request('PUT', prefix+'/users/profile', user_profile, token)
roles = {v['name']:v for v in request('GET', prefix+'/roles', token=token)}
for profile in profiles:
    name = profile['realmRole']
    if name not in roles:
        request('POST', prefix+'/roles', {'name':name}, token)
        roles[name] = request('GET', prefix+'/roles/'+name, token=token)
# Same public password as the existing local realm fixture; no external credential is stored.
fixture = json.loads((root/'apis/OpenEcommerceCore/infra/keycloak/realm-export.json').read_text())
local_password = next(u for u in fixture['users'] if u['username']=='dev')['credentials'][0]['value']
for profile in profiles:
    user_name = profile['username']
    assert user_name.startswith('profile-')
    users = request('GET', prefix+'/users?'+urllib.parse.urlencode({'username':user_name,'exact':'true'}), token=token)
    body = {'username':user_name, 'enabled':True, 'emailVerified':True, 'email':profile['email'],
            'firstName':profile['name'].split()[0], 'lastName':' '.join(profile['name'].split()[1:]), 'requiredActions':[],
            'attributes':{'courier_id':[courier_id]} if profile['realmRole']=='Driver' else {}}
    if not users:
        request('POST', prefix+'/users', body, token)
        users = request('GET', prefix+'/users?'+urllib.parse.urlencode({'username':user_name,'exact':'true'}), token=token)
    user_path = prefix+'/users/'+users[0]['id']
    request('PUT', user_path, body, token)
    request('PUT', user_path+'/reset-password', {'type':'password','value':local_password,'temporary':False}, token)
    current = request('GET', user_path+'/role-mappings/realm', token=token)
    # Exactly one workspace role; retain only Keycloak's ordinary default roles.
    extra = [v for v in current if v['name'] in roles and v['name'] != profile['realmRole'] and not v['name'].startswith('default-') and v['name'] not in ('offline_access','uma_authorization')]
    if extra: request('DELETE', user_path+'/role-mappings/realm', extra, token)
    request('POST', user_path+'/role-mappings/realm', [roles[profile['realmRole']]], token)
client = request('GET', prefix+'/clients?clientId=open-ecommerce-frontend', token=token)[0]
mapper_path = prefix+'/clients/'+client['id']+'/protocol-mappers/models'
mapper = {'name':'courier-assignment','protocol':'openid-connect','protocolMapper':'oidc-usermodel-attribute-mapper',
          'consentRequired':False,'config':{'user.attribute':'courier_id','claim.name':'courier_id','jsonType.label':'String',
          'access.token.claim':'true','id.token.claim':'false','userinfo.token.claim':'false','multivalued':'false'}}
current = next((v for v in request('GET', mapper_path, token=token) if v['name']==mapper['name']), None)
if current:
    mapper['id']=current['id']; request('PUT', mapper_path+'/'+current['id'], mapper, token)
else: request('POST', mapper_path, mapper, token)
print(f'Provisioned {len(profiles)} local demonstration identities with one workspace role each.')
