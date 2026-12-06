class CollaboratorModel {
  final String id;
  final String name;
  final String cpf;
  final String email;
  final String phone;
  final String roleTitle;
  final String department;
  final String hireDate;
  final String status; // ACTIVE, ON_LEAVE, VACATION, TERMINATED
  final String contractType; // CLT, PJ
  final String avatarInitials;

  const CollaboratorModel({
    required this.id,
    required this.name,
    required this.cpf,
    required this.email,
    required this.phone,
    required this.roleTitle,
    required this.department,
    required this.hireDate,
    required this.status,
    required this.contractType,
    required this.avatarInitials,
  });

  bool get isActive => status == 'ACTIVE';
  bool get isOnLeave => status == 'ON_LEAVE';
  bool get isVacation => status == 'VACATION';

  factory CollaboratorModel.fromJson(Map<String, dynamic> json) {
    return CollaboratorModel(
      id: json['id'] as String? ?? '',
      name: json['name'] as String? ?? '',
      cpf: json['cpf'] as String? ?? '',
      email: json['email'] as String? ?? '',
      phone: json['phone'] as String? ?? '',
      roleTitle: json['roleTitle'] as String? ?? '',
      department: json['department'] as String? ?? 'Operations',
      hireDate: json['hireDate'] as String? ?? '',
      status: json['status'] as String? ?? 'ACTIVE',
      contractType: json['contractType'] as String? ?? 'CLT',
      avatarInitials: json['avatarInitials'] as String? ?? 'CO',
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'name': name,
    'cpf': cpf,
    'email': email,
    'phone': phone,
    'roleTitle': roleTitle,
    'department': department,
    'hireDate': hireDate,
    'status': status,
    'contractType': contractType,
    'avatarInitials': avatarInitials,
  };
}

class ContractModel {
  final String id;
  final String collaboratorId;
  final String collaboratorName;
  final String roleTitle;
  final String contractType; // CLT, PJ
  final double monthlyBaseSalary;
  final int weeklyHours;
  final String status; // ACTIVE, SUSPENDED, TERMINATED
  final String startDate;
  final double inssDeduction;
  final double irrfDeduction;
  final double fgtsAmount;

  const ContractModel({
    required this.id,
    required this.collaboratorId,
    required this.collaboratorName,
    required this.roleTitle,
    required this.contractType,
    required this.monthlyBaseSalary,
    required this.weeklyHours,
    required this.status,
    required this.startDate,
    required this.inssDeduction,
    required this.irrfDeduction,
    required this.fgtsAmount,
  });

  double get netSalary => monthlyBaseSalary - inssDeduction - irrfDeduction;
  double get totalCompanyCost => monthlyBaseSalary + fgtsAmount + (contractType == 'CLT' ? monthlyBaseSalary * 0.28 : 0.0);

  factory ContractModel.fromJson(Map<String, dynamic> json) {
    return ContractModel(
      id: json['id'] as String? ?? '',
      collaboratorId: json['collaboratorId'] as String? ?? '',
      collaboratorName: json['collaboratorName'] as String? ?? '',
      roleTitle: json['roleTitle'] as String? ?? '',
      contractType: json['contractType'] as String? ?? 'CLT',
      monthlyBaseSalary: (json['monthlyBaseSalary'] as num?)?.toDouble() ?? 0.0,
      weeklyHours: json['weeklyHours'] as int? ?? 44,
      status: json['status'] as String? ?? 'ACTIVE',
      startDate: json['startDate'] as String? ?? '',
      inssDeduction: (json['inssDeduction'] as num?)?.toDouble() ?? 0.0,
      irrfDeduction: (json['irrfDeduction'] as num?)?.toDouble() ?? 0.0,
      fgtsAmount: (json['fgtsAmount'] as num?)?.toDouble() ?? 0.0,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'collaboratorId': collaboratorId,
    'collaboratorName': collaboratorName,
    'roleTitle': roleTitle,
    'contractType': contractType,
    'monthlyBaseSalary': monthlyBaseSalary,
    'weeklyHours': weeklyHours,
    'status': status,
    'startDate': startDate,
    'inssDeduction': inssDeduction,
    'irrfDeduction': irrfDeduction,
    'fgtsAmount': fgtsAmount,
  };
}

class DriverShiftModel {
  final String id;
  final String driverId;
  final String driverName;
  final String vehiclePlate;
  final String vehicleModel;
  final String shiftType; // MORNING, AFTERNOON, NIGHT, FLEET_ROTATION
  final String scheduledStart;
  final String scheduledEnd;
  final String status; // ON_DUTY, OFF_DUTY, IN_TRANSIT
  final double overtimeHours;
  final String cnhCategory; // A, B, AB, D
  final String cnhExpiration;
  final bool cnhValid;

  const DriverShiftModel({
    required this.id,
    required this.driverId,
    required this.driverName,
    required this.vehiclePlate,
    required this.vehicleModel,
    required this.shiftType,
    required this.scheduledStart,
    required this.scheduledEnd,
    required this.status,
    required this.overtimeHours,
    required this.cnhCategory,
    required this.cnhExpiration,
    required this.cnhValid,
  });

  bool get isOnDuty => status == 'ON_DUTY' || status == 'IN_TRANSIT';

  bool get hasLicenceDetails => cnhCategory.trim().isNotEmpty && cnhExpiration.trim().isNotEmpty;

  factory DriverShiftModel.fromJson(Map<String, dynamic> json) {
    return DriverShiftModel(
      id: json['id'] as String? ?? '',
      driverId: json['driverId'] as String? ?? '',
      driverName: json['driverName'] as String? ?? '',
      vehiclePlate: json['vehiclePlate'] as String? ?? '',
      vehicleModel: json['vehicleModel'] as String? ?? '',
      shiftType: json['shiftType'] as String? ?? '',
      scheduledStart: json['scheduledStart'] as String? ?? '',
      scheduledEnd: json['scheduledEnd'] as String? ?? '',
      status: json['status'] as String? ?? 'OFF_DUTY',
      overtimeHours: (json['overtimeHours'] as num?)?.toDouble() ?? 0.0,
      cnhCategory: json['cnhCategory'] as String? ?? '',
      cnhExpiration: json['cnhExpiration'] as String? ?? '',
      cnhValid: json['cnhValid'] as bool? ?? false,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'driverId': driverId,
    'driverName': driverName,
    'vehiclePlate': vehiclePlate,
    'vehicleModel': vehicleModel,
    'shiftType': shiftType,
    'scheduledStart': scheduledStart,
    'scheduledEnd': scheduledEnd,
    'status': status,
    'overtimeHours': overtimeHours,
    'cnhCategory': cnhCategory,
    'cnhExpiration': cnhExpiration,
    'cnhValid': cnhValid,
  };
}

class JobApplicationModel {
  final String id;
  final String candidateName;
  final String email;
  final String phone;
  final String positionApplied;
  final String department;
  final String stage; // APPLIED, SCREENING, TECH_INTERVIEW, OFFER_SENT, HIRED, REJECTED
  final String appliedDate;
  final double expectedSalary;
  final int matchScore; // Percentage 0-100

  const JobApplicationModel({
    required this.id,
    required this.candidateName,
    required this.email,
    required this.phone,
    required this.positionApplied,
    required this.department,
    required this.stage,
    required this.appliedDate,
    required this.expectedSalary,
    required this.matchScore,
  });

  factory JobApplicationModel.fromJson(Map<String, dynamic> json) {
    return JobApplicationModel(
      id: json['id'] as String? ?? '',
      candidateName: json['candidateName'] as String? ?? '',
      email: json['email'] as String? ?? '',
      phone: json['phone'] as String? ?? '',
      positionApplied: json['positionApplied'] as String? ?? '',
      department: json['department'] as String? ?? 'Engineering',
      stage: json['stage'] as String? ?? 'APPLIED',
      appliedDate: json['appliedDate'] as String? ?? '',
      expectedSalary: (json['expectedSalary'] as num?)?.toDouble() ?? 0.0,
      matchScore: json['matchScore'] as int? ?? 85,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'candidateName': candidateName,
    'email': email,
    'phone': phone,
    'positionApplied': positionApplied,
    'department': department,
    'stage': stage,
    'appliedDate': appliedDate,
    'expectedSalary': expectedSalary,
    'matchScore': matchScore,
  };
}
