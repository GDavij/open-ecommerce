class StateTaxRateModel {
  final String id;
  final String stateCode;
  final double standardIcmsRate;
  final double interstateRate;
  final double fecpRate;
  final double pisRate;
  final double cofinsRate;
  final int effectiveYear;
  final DateTime updatedAt;

  String get stateName => switch (stateCode.toUpperCase()) {
        'SP' => 'São Paulo',
        'RJ' => 'Rio de Janeiro',
        'MG' => 'Minas Gerais',
        'PR' => 'Paraná',
        'RS' => 'Rio Grande do Sul',
        'SC' => 'Santa Catarina',
        'BA' => 'Bahia',
        'PE' => 'Pernambuco',
        'CE' => 'Ceará',
        'DF' => 'Distrito Federal',
        'GO' => 'Goiás',
        'ES' => 'Espírito Santo',
        'AM' => 'Amazonas',
        _ => 'Estado $stateCode',
      };

  double get internalIcmsRate => standardIcmsRate;
  double get interstateIcmsRate => interstateRate;
  double get fcpRate => fecpRate;
  bool get isActive => true;

  StateTaxRateModel({
    required this.id,
    required this.stateCode,
    required this.standardIcmsRate,
    required this.interstateRate,
    required this.fecpRate,
    required this.pisRate,
    required this.cofinsRate,
    required this.effectiveYear,
    required this.updatedAt,
  });

  factory StateTaxRateModel.fromJson(Map<String, dynamic> json) {
    return StateTaxRateModel(
      id: json['id']?.toString() ?? '',
      stateCode: json['stateCode']?.toString() ?? '',
      standardIcmsRate: (json['standardIcmsRate'] as num?)?.toDouble() ?? 0.0,
      interstateRate: (json['interstateRate'] as num?)?.toDouble() ?? 0.0,
      fecpRate: (json['fecpRate'] as num?)?.toDouble() ?? 0.0,
      pisRate: (json['pisRate'] as num?)?.toDouble() ?? 0.0,
      cofinsRate: (json['cofinsRate'] as num?)?.toDouble() ?? 0.0,
      effectiveYear: json['effectiveYear'] as int? ?? DateTime.now().year,
      updatedAt: json['updatedAt'] != null
          ? DateTime.parse(json['updatedAt'])
          : DateTime.now(),
    );
  }
}
