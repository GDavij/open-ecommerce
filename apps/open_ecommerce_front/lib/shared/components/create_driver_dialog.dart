import 'package:flutter/material.dart';

import 'package:open_ecommerce_front/domains/human_resources/data/human_resources_api.dart';

Future<void> showCreateDriverDialog(BuildContext context) async {
  final firstName = TextEditingController();
  final lastName = TextEditingController();
  final email = TextEditingController();
  final phone = TextEditingController();
  final age = TextEditingController();
  final password = TextEditingController();
  final salary = TextEditingController(text: '1500');
  final accepted = await showDialog<bool>(
    context: context,
    builder: (ctx) => AlertDialog(
      title: const Text('Create driver'),
      content: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(
              controller: firstName,
              decoration: const InputDecoration(labelText: 'First name'),
            ),
            TextField(
              controller: lastName,
              decoration: const InputDecoration(labelText: 'Last name'),
            ),
            TextField(
              controller: email,
              decoration: const InputDecoration(labelText: 'Email'),
            ),
            TextField(
              controller: phone,
              decoration: const InputDecoration(labelText: 'Phone'),
            ),
            TextField(
              controller: age,
              decoration: const InputDecoration(labelText: 'Age'),
              keyboardType: TextInputType.number,
            ),
            TextField(
              controller: password,
              decoration: const InputDecoration(labelText: 'Password'),
              obscureText: true,
            ),
            TextField(
              controller: salary,
              decoration: const InputDecoration(labelText: 'Monthly salary'),
              keyboardType: TextInputType.number,
            ),
          ],
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(ctx, false),
          child: const Text('Cancel'),
        ),
        TextButton(
          onPressed: () => Navigator.pop(ctx, true),
          child: const Text('Create'),
        ),
      ],
    ),
  );
  if (accepted != true || !context.mounted) return;
  final parsedAge = int.tryParse(age.text.trim());
  final parsedSalary = double.tryParse(salary.text.trim());
  if (parsedAge == null ||
      parsedAge <= 12 ||
      parsedSalary == null ||
      parsedSalary <= 1100) {
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text('Age must be over 12 and salary over 1100.'),
      ),
    );
    return;
  }
  final created = await HumanResourcesApi().collaborators.createDriver(
    firstName: firstName.text.trim(),
    lastName: lastName.text.trim(),
    email: email.text.trim(),
    phone: phone.text.trim(),
    age: parsedAge,
    password: password.text,
    monthlySalary: parsedSalary,
  );
  if (!context.mounted) return;
  if (!created) {
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text(
          'Driver was not created. The role endpoint did not accept it.',
        ),
      ),
    );
    return;
  }
  ScaffoldMessenger.of(context).showSnackBar(
    const SnackBar(
      content: Text(
        'Driver created in Human Resources. Account provisioning is separate from workspace profiles.',
      ),
    ),
  );
}
