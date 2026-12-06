#!/usr/bin/env python3
"""Configure the dedicated public browser client on the existing local Keycloak realm."""
from pathlib import Path
import json
import subprocess
import urllib.parse
import urllib.request

root=Path(__file__).resolve().parents[2]
base='http://localhost:8085'
container=json.loads(subprocess.check_output(['podman','inspect','Core-Keycloak-0']))[0]
env=dict(v.split('=',1) for v in container['Config']['Env'] if '=' in v)
username=env.get('KC_BOOTSTRAP_ADMIN_USERNAME',env.get('KEYCLOAK_ADMIN'))
password=env.get('KC_BOOTSTRAP_ADMIN_PASSWORD',env.get('KEYCLOAK_ADMIN_PASSWORD'))
if not username or not password:raise SystemExit('Local Keycloak bootstrap credentials are unavailable.')

def request(method,path,body=None,token=None,form=False):
    headers={'Content-Type':'application/x-www-form-urlencoded' if form else 'application/json'}
    if token:headers['Authorization']='Bearer '+token
    data=(urllib.parse.urlencode(body) if form else json.dumps(body)).encode() if body is not None else None
    with urllib.request.urlopen(urllib.request.Request(base+path,data=data,headers=headers,method=method),timeout=30) as response:
        raw=response.read();return json.loads(raw) if raw else None

token=request('POST','/realms/master/protocol/openid-connect/token',{'grant_type':'password','client_id':'admin-cli','username':username,'password':password},form=True)['access_token']
prefix='/admin/realms/openecommerce'
export=json.loads((root/'apis/OpenEcommerceCore/infra/keycloak/realm-export.json').read_text())
client=next(c for c in export['clients'] if c['clientId']=='open-ecommerce-browser')
current=request('GET',prefix+'/clients?clientId=open-ecommerce-browser',token=token)
if current:
    client['id']=current[0]['id'];request('PUT',prefix+'/clients/'+client['id'],client,token)
else:request('POST',prefix+'/clients',client,token)
# Rotate public-client refresh tokens. The demo password-grant client remains separate.
request('PUT',prefix,{'revokeRefreshToken':True,'refreshTokenMaxReuse':0},token)
print('Configured the local public browser client: authorization code, required S256 PKCE, exact callback/logout URLs and refresh-token rotation. Password grants disabled for this client.')
