import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../../shared/components/create_driver_dialog.dart';
import 'package:flutter/material.dart';
import '../../../core/auth/permission_service.dart';
import '../../../core/models/hr_model.dart';
import 'package:open_ecommerce_front/domains/human_resources/data/human_resources_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/accessible_tab_strip.dart';
import '../../../shared/components/status_badge.dart';

class RhScreen extends StatefulWidget {
  final HumanResourcesApi? apiClient;
  final ShippingApi? shippingApi;

  const RhScreen({super.key, this.apiClient, this.shippingApi});

  @override
  State<RhScreen> createState() => _RhScreenState();
}

class _RhScreenState extends State<RhScreen> with SingleTickerProviderStateMixin {
  late final HumanResourcesApi _api;
  late final ShippingApi _shippingApi = widget.shippingApi ?? ShippingApi(transport: _api.transport);
  late final TabController _tabController;

  bool _loading = true;
  String _searchQuery = '';
  String _selectedDepartment = 'ALL';
  final String _selectedStatus = 'ALL';

  List<CollaboratorModel> _collaborators = [];
  List<ContractModel> _contracts = [];
  List<DriverShiftModel> _shifts = [];
  List<JobApplicationModel> _jobApplications = [];

  @override
  void initState() {
    super.initState();
    _api = widget.apiClient ?? HumanResourcesApi();
    _tabController = TabController(length: 4, vsync: this);
    _loadData();
  }

  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  Future<void> _loadData() async {
    setState(() => _loading = true);
    final cols = await _api.collaborators.getCollaborators();
    final cts = await _api.contracts.getContracts();
    final shs = await _shippingApi.couriers.getDriverShifts();
    final jobs = await _api.applications.getJobApplications();

    if (mounted) {
      setState(() {
        _collaborators = cols;
        _contracts = cts;
        _shifts = shs;
        _jobApplications = jobs;
        _loading = false;
      });
    }
  }

  List<CollaboratorModel> get _filteredCollaborators {
    return _collaborators.where((c) {
      if (_selectedDepartment != 'ALL' && c.department != _selectedDepartment) {
        return false;
      }
      if (_selectedStatus != 'ALL' && c.status != _selectedStatus) {
        return false;
      }
      if (_searchQuery.isNotEmpty) {
        final q = _searchQuery.toLowerCase();
        return c.name.toLowerCase().contains(q) ||
            c.cpf.contains(q) ||
            c.email.toLowerCase().contains(q) ||
            c.roleTitle.toLowerCase().contains(q);
      }
      return true;
    }).toList();
  }

  @override
  Widget build(BuildContext context) {
    final isDark = AppColors.isDark;

    return Scaffold(
      backgroundColor: AppColors.voidBackground,
      body: SafeArea(
        child: Column(
          children: [
            _buildHeader(isDark),
            _buildTabBar(isDark),
            Expanded(
              child: _loading
                  ? const Center(child: CircularProgressIndicator())
                  : TabBarView(
                      controller: _tabController,
                      children: [
                        _buildCollaboratorsTab(isDark),
                        _buildContractsTab(isDark),
                        _buildShiftsTab(isDark),
                        _buildRecruitmentTab(isDark),
                      ],
                    ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildHeader(bool isDark) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 20),
      decoration: BoxDecoration(
        color: AppColors.surface,
        border: Border(bottom: BorderSide(color: AppColors.border)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            crossAxisAlignment: CrossAxisAlignment.center,
            children: [
              Container(
                width: 44,
                height: 44,
                decoration: BoxDecoration(
                  color: const Color(0xFFEC4899).withValues(alpha: 0.15),
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: const Color(0xFFEC4899).withValues(alpha: 0.3)),
                ),
                child: const Center(
                  child: Icon(Icons.people_alt_outlined, color: Color(0xFFEC4899), size: 24),
                ),
              ),
              const SizedBox(width: 16),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Human Resources & Staff Operations',
                      style: AppTypography.h1.copyWith(fontSize: 22),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      'CLT/PJ Collaborator Master, Brazilian Labor Payroll, Driver Escalas, and Talent Funnel',
                      style: AppTypography.bodySmall,
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 16),
              _buildHeaderMetricBadge(
                label: 'TOTAL STAFF',
                value: '${_collaborators.length}',
                color: AppColors.primary,
              ),
              const SizedBox(width: 8),
              _buildHeaderMetricBadge(
                label: 'DRIVERS ON-DUTY',
                value: '${_shifts.where((s) => s.isOnDuty).length} Active',
                color: AppColors.success,
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildHeaderMetricBadge({required String label, required String value, required Color color}) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(8),
        border: Border.all(color: color.withValues(alpha: 0.25)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(label, style: AppTypography.caption.copyWith(fontSize: 9, fontWeight: FontWeight.bold, color: color)),
          const SizedBox(height: 2),
          Text(value, style: AppTypography.h3.copyWith(fontSize: 13, color: AppColors.textPrimary)),
        ],
      ),
    );
  }

  Widget _buildTabBar(bool isDark) {
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 8),
      child: AccessibleTabStrip(
        controller: _tabController,
        tabs: [
          AccessibleTabItem(
            label: 'Collaborators Directory (${_collaborators.length})',
            icon: Icons.people_outline,
          ),
          const AccessibleTabItem(
            label: 'Contracts & Payroll Ledger',
            icon: Icons.assignment_outlined,
          ),
          const AccessibleTabItem(
            label: 'Fleet Driver Rosters & Shifts',
            icon: Icons.local_shipping_outlined,
          ),
          AccessibleTabItem(
            label: 'Recruitment Funnel (${_jobApplications.length})',
            icon: Icons.work_outline,
          ),
        ],
      ),
    );
  }

  // --- TAB 1: Collaborators Directory ---

  Widget _buildCollaboratorsTab(bool isDark) {
    final filtered = _filteredCollaborators;

    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Department Headcount Bar Gauge
          _buildDepartmentDistributionBar(isDark),

          // Filter Bar
          Container(
            padding: const EdgeInsets.all(14),
            decoration: BoxDecoration(
              color: AppColors.surface,
              borderRadius: BorderRadius.circular(10),
              border: Border.all(color: AppColors.border),
            ),
            child: Wrap(
              alignment: WrapAlignment.spaceBetween,
              crossAxisAlignment: WrapCrossAlignment.center,
              spacing: 12,
              runSpacing: 10,
              children: [
                SizedBox(
                  width: 280,
                  height: 38,
                  child: TextField(
                    decoration: InputDecoration(
                      hintText: 'Search by name, role, CPF...',
                      prefixIcon: const Icon(Icons.search, size: 18),
                      contentPadding: const EdgeInsets.symmetric(vertical: 0, horizontal: 12),
                    ),
                    onChanged: (v) => setState(() => _searchQuery = v),
                  ),
                ),
                Wrap(
                  spacing: 6,
                  children: [
                    'ALL',
                    'Engineering',
                    'Logistics',
                    'Finance',
                    'Human Resources',
                    'Invoicing',
                    'Warehousing'
                  ].map((dept) {
                    final isSel = _selectedDepartment == dept;
                    return ChoiceChip(
                      label: Text(dept, style: TextStyle(fontSize: 11, color: isSel ? Colors.white : AppColors.textSecondary)),
                      selected: isSel,
                      selectedColor: AppColors.primary,
                      backgroundColor: AppColors.surfaceElevated,
                      onSelected: (_) => setState(() => _selectedDepartment = dept),
                    );
                  }).toList(),
                ),
              ],
            ),
          ),
          const SizedBox(height: 16),

          // Collaborators List
          Expanded(
            child: ListView.separated(
              itemCount: filtered.length,
              separatorBuilder: (_, _) => const SizedBox(height: 10),
              itemBuilder: (context, index) {
                final col = filtered[index];
                return _buildCollaboratorCard(col, isDark);
              },
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildCollaboratorCard(CollaboratorModel col, bool isDark) {
    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Row(
        children: [
          CircleAvatar(
            radius: 20,
            backgroundColor: AppColors.primary.withValues(alpha: 0.18),
            child: Text(col.avatarInitials, style: const TextStyle(fontWeight: FontWeight.bold, color: AppColors.primary)),
          ),
          const SizedBox(width: 14),
          Expanded(
            flex: 3,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(col.name, style: AppTypography.h3.copyWith(fontSize: 14, color: AppColors.textPrimary)),
                const SizedBox(height: 2),
                Text('${col.roleTitle} • ${col.department}', style: AppTypography.bodySmall),
              ],
            ),
          ),
          Expanded(
            flex: 2,
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text('CPF: ${col.cpf}', style: AppTypography.monoSmall.copyWith(fontSize: 11)),
                const SizedBox(height: 2),
                Text(col.email, style: AppTypography.caption),
              ],
            ),
          ),
          Container(
            padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
            decoration: BoxDecoration(
              color: col.contractType == 'CLT' ? AppColors.primaryGlow : AppColors.infoBg,
              borderRadius: BorderRadius.circular(4),
              border: Border.all(color: col.contractType == 'CLT' ? AppColors.primary : AppColors.info),
            ),
            child: Text(col.contractType, style: TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: col.contractType == 'CLT' ? AppColors.primaryHover : AppColors.info)),
          ),
          const SizedBox(width: 12),
          StatusBadge(status: col.status),
          const SizedBox(width: 12),
          IconButton(
            icon: const Icon(Icons.more_vert, size: 18),
            onPressed: () => _showCollaboratorActionsDialog(col),
          ),
        ],
      ),
    );
  }

  void _showCollaboratorActionsDialog(CollaboratorModel col) {
    showDialog(
      context: context,
      builder: (ctx) {
        final canManage = UserSessionController.instance.hasPermission(AppPermission.hrManageStaff);
        return AlertDialog(
          backgroundColor: AppColors.surface,
          title: Text(col.name, style: AppTypography.h2),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Role: ${col.roleTitle}', style: AppTypography.bodyMedium),
              Text('Department: ${col.department}', style: AppTypography.bodyMedium),
              Text('Contract: ${col.contractType} (Hired: ${col.hireDate})', style: AppTypography.bodyMedium),
              Text('Phone: ${col.phone}', style: AppTypography.bodyMedium),
              const SizedBox(height: 16),
              if (!canManage)
                Container(
                  padding: const EdgeInsets.all(10),
                  decoration: BoxDecoration(
                    color: AppColors.warningBg,
                    borderRadius: BorderRadius.circular(6),
                    border: Border.all(color: AppColors.warningBorder),
                  ),
                  child: Row(
                    children: [
                      const Icon(Icons.lock_outline, size: 16, color: AppColors.warning),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          'Action Blocked: hrManageStaff permission required to modify status.',
                          style: AppTypography.caption.copyWith(color: AppColors.warning),
                        ),
                      ),
                    ],
                  ),
                ),
            ],
          ),
          actions: [
            TextButton(
              onPressed: () => Navigator.pop(ctx),
              child: const Text('Close'),
            ),
            if (canManage)
              ElevatedButton(
                style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary),
                onPressed: () {
                  Navigator.pop(ctx);
                  ScaffoldMessenger.of(context).showSnackBar(
                    SnackBar(content: Text('Status updated for ${col.name}')),
                  );
                },
                child: const Text('Set Vacation / Leave', style: TextStyle(color: Colors.white)),
              ),
          ],
        );
      },
    );
  }

  // --- TAB 2: Contracts & Payroll Ledger ---

  Widget _buildContractsTab(bool isDark) {
    double totalGross = _contracts.fold(0.0, (acc, c) => acc + c.monthlyBaseSalary);
    double totalInss = _contracts.fold(0.0, (acc, c) => acc + c.inssDeduction);
    double totalIrrf = _contracts.fold(0.0, (acc, c) => acc + c.irrfDeduction);
    double totalFgts = _contracts.fold(0.0, (acc, c) => acc + c.fgtsAmount);
    double totalNet = _contracts.fold(0.0, (acc, c) => acc + c.netSalary);

    final canSettlePayroll = UserSessionController.instance.hasAnyPermission([
      AppPermission.hrManageContracts,
      AppPermission.financeSettleInvoice,
    ]);

    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Payroll Overview Cards
          Row(
            children: [
              Expanded(
                child: _buildPayrollSummaryCard(
                  title: 'GROSS BASE PAYROLL',
                  amount: 'R\$ ${totalGross.toStringAsFixed(2)}',
                  subtitle: '${_contracts.length} active registered contracts',
                  color: AppColors.primary,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: _buildPayrollSummaryCard(
                  title: 'LABOR WITHHOLDING (INSS/IRRF)',
                  amount: 'R\$ ${(totalInss + totalIrrf).toStringAsFixed(2)}',
                  subtitle: 'Govt Revenue Guia DARF/INSS',
                  color: AppColors.warning,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: _buildPayrollSummaryCard(
                  title: 'FGTS PROVISION (8%)',
                  amount: 'R\$ ${totalFgts.toStringAsFixed(2)}',
                  subtitle: 'Caixa Econômica Federal Escrow',
                  color: AppColors.info,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: _buildPayrollSummaryCard(
                  title: 'NET PAYROLL DISBURSED',
                  amount: 'R\$ ${totalNet.toStringAsFixed(2)}',
                  subtitle: 'Direct Collaborator Bank Wire',
                  color: AppColors.success,
                ),
              ),
            ],
          ),
          const SizedBox(height: 20),

          // Actions Header
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text('Itemized Active Contracts Ledger', style: AppTypography.h2.copyWith(fontSize: 16)),
              ElevatedButton.icon(
                icon: const Icon(Icons.account_balance, size: 16, color: Colors.white),
                label: const Text('Disburse Monthly Payroll', style: TextStyle(color: Colors.white)),
                style: ElevatedButton.styleFrom(
                  backgroundColor: canSettlePayroll ? AppColors.success : AppColors.textDisabled,
                  padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 10),
                ),
                onPressed: canSettlePayroll
                    ? () {
                        ScaffoldMessenger.of(context).showSnackBar(
                          const SnackBar(content: Text('The HR module stores the contract. It does not disburse payroll.')),
                        );
                      }
                    : null,
              ),
            ],
          ),
          const SizedBox(height: 14),

          // Contracts Table
          Expanded(
            child: Container(
              decoration: BoxDecoration(
                color: AppColors.surface,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: AppColors.border),
              ),
              child: ListView.separated(
                itemCount: _contracts.length,
                separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                itemBuilder: (context, index) {
                  final ct = _contracts[index];
                  return Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                    child: Row(
                      children: [
                        Expanded(
                          flex: 3,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(ct.collaboratorName, style: AppTypography.h3.copyWith(fontSize: 13, color: AppColors.textPrimary)),
                              Text('${ct.roleTitle} • ${ct.contractType} (${ct.weeklyHours}h/wk)', style: AppTypography.caption),
                            ],
                          ),
                        ),
                        Expanded(
                          flex: 2,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text('Gross: R\$ ${ct.monthlyBaseSalary.toStringAsFixed(2)}', style: AppTypography.bodySmall),
                              Text('FGTS: R\$ ${ct.fgtsAmount.toStringAsFixed(2)}', style: AppTypography.caption),
                            ],
                          ),
                        ),
                        Expanded(
                          flex: 2,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text('Deductions: -R\$ ${(ct.inssDeduction + ct.irrfDeduction).toStringAsFixed(2)}', style: AppTypography.bodySmall.copyWith(color: AppColors.warning)),
                              Text('INSS: ${ct.inssDeduction.toStringAsFixed(2)} • IRRF: ${ct.irrfDeduction.toStringAsFixed(2)}', style: AppTypography.caption),
                            ],
                          ),
                        ),
                        Expanded(
                          flex: 2,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.end,
                            children: [
                              Text('Net: R\$ ${ct.netSalary.toStringAsFixed(2)}', style: AppTypography.monoSmall.copyWith(fontSize: 13, color: AppColors.success, fontWeight: FontWeight.bold)),
                              Text('Company Cost: R\$ ${ct.totalCompanyCost.toStringAsFixed(2)}', style: AppTypography.caption),
                            ],
                          ),
                        ),
                      ],
                    ),
                  );
                },
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildPayrollSummaryCard({required String title, required String amount, required String subtitle, required Color color}) {
    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(title, style: AppTypography.caption.copyWith(fontSize: 9, fontWeight: FontWeight.bold, color: color)),
          const SizedBox(height: 6),
          Text(amount, style: AppTypography.h2.copyWith(fontSize: 18, color: AppColors.textPrimary)),
          const SizedBox(height: 4),
          Text(subtitle, style: AppTypography.caption),
        ],
      ),
    );
  }

  // --- TAB 3: Fleet Driver Rosters & Shifts ---

  Widget _buildShiftsTab(bool isDark) {
    final canManageShifts = UserSessionController.instance.hasPermission(AppPermission.hrManageShifts);

    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 16,
            runSpacing: 8,
            alignment: WrapAlignment.spaceBetween,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Courier Fleet Driver Escalas & Rosters', style: AppTypography.h2.copyWith(fontSize: 16)),
                  Text('On-duty schedules, vehicle assignment, CNH license verification, and overtime ledger', style: AppTypography.bodySmall),
                ],
              ),
              if (UserSessionController.instance.hasPermission(AppPermission.hrManageStaff))
                OutlinedButton.icon(
                  onPressed: () async {
                    await showCreateDriverDialog(context);
                    if (mounted) await _loadData();
                  },
                  icon: const Icon(Icons.person_add_alt_1), label: const Text('Create driver'),
                ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                decoration: BoxDecoration(
                  color: AppColors.primaryGlow,
                  borderRadius: BorderRadius.circular(6),
                ),
                child: Text('São Paulo Distribution Sector SP-01', style: AppTypography.caption.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold)),
              ),
            ],
          ),
          const SizedBox(height: 16),

          Expanded(
            child: GridView.builder(
              gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: 2,
                crossAxisSpacing: 16,
                mainAxisSpacing: 16,
                mainAxisExtent: 210,
              ),
              itemCount: _shifts.length,
              itemBuilder: (context, index) {
                final shift = _shifts[index];
                final vehicle = [shift.vehicleModel.trim(), shift.vehiclePlate.trim()]
                    .where((value) => value.isNotEmpty).join(' • ');
                final hours = [shift.scheduledStart.trim(), shift.scheduledEnd.trim()]
                    .where((value) => value.isNotEmpty).join(' – ');
                final schedule = [shift.shiftType.trim(), hours]
                    .where((value) => value.isNotEmpty).join(' • ');
                final licenceLabel = !shift.hasLicenceDetails
                    ? 'CNH not provided'
                    : 'CNH Cat. ${shift.cnhCategory} ${shift.cnhValid ? 'Valid' : 'Not valid'}';
                final licenceColor = !shift.hasLicenceDetails
                    ? AppColors.textMuted
                    : shift.cnhValid ? AppColors.success : AppColors.error;

                return Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(10),
                    border: Border.all(color: AppColors.border),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Row(
                            children: [
                              Icon(
                                shift.vehicleModel.contains('Moto') ? Icons.two_wheeler : Icons.local_shipping,
                                size: 20,
                                color: AppColors.primary,
                              ),
                              const SizedBox(width: 8),
                              Text(shift.driverName, style: AppTypography.h3.copyWith(fontSize: 14, color: AppColors.textPrimary)),
                            ],
                          ),
                          StatusBadge(status: shift.status),
                        ],
                      ),
                      const SizedBox(height: 8),
                      Text('Vehicle: ${vehicle.isEmpty ? 'Not assigned' : vehicle}', style: AppTypography.bodySmall),
                      Text('Shift: ${schedule.isEmpty ? 'Not scheduled' : schedule}', style: AppTypography.caption),
                      const SizedBox(height: 8),
                      Row(
                        children: [
                          Container(
                            padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                            decoration: BoxDecoration(
                              color: !shift.hasLicenceDetails ? AppColors.surfaceElevated : shift.cnhValid ? AppColors.successBg : AppColors.errorBg,
                              borderRadius: BorderRadius.circular(4),
                              border: Border.all(color: licenceColor.withValues(alpha: 0.3)),
                            ),
                            child: Text(licenceLabel, style: TextStyle(fontSize: 10, color: licenceColor, fontWeight: FontWeight.bold)),
                          ),
                          const SizedBox(width: 8),
                          if (shift.overtimeHours > 0)
                            Container(
                              padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                              decoration: BoxDecoration(
                                color: AppColors.warningBg,
                                borderRadius: BorderRadius.circular(4),
                              ),
                              child: Text('+${shift.overtimeHours}h Overtime', style: const TextStyle(fontSize: 10, color: AppColors.warning, fontWeight: FontWeight.bold)),
                            ),
                        ],
                      ),
                      const Spacer(),
                      Row(
                        mainAxisAlignment: MainAxisAlignment.end,
                        children: [
                          OutlinedButton(
                            style: OutlinedButton.styleFrom(padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6)),
                            onPressed: canManageShifts
                                ? () async {
                                    final ok = await _shippingApi.couriers.setCourierActive(shift.id, !shift.isOnDuty);
                                    if (!context.mounted) return;
                                    if (ok) {
                                      await _loadData();
                                    } else {
                                      ScaffoldMessenger.of(context).showSnackBar(
                                        SnackBar(content: Text('Could not update ${shift.driverName} in Shipping.')),
                                      );
                                    }
                                  }
                                : null,
                            child: Text(shift.isOnDuty ? 'Clock Out / End Shift' : 'Clock In / Start Shift', style: const TextStyle(fontSize: 11)),
                          ),
                        ],
                      ),
                    ],
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }

  // --- TAB 4: Recruitment & Talent Funnel ---

  Widget _buildRecruitmentTab(bool isDark) {
    final canManageRecruitment = UserSessionController.instance.hasPermission(AppPermission.hrManageRecruitment);

    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Hiring Funnel & Open Positions', style: AppTypography.h2.copyWith(fontSize: 16)),
                  Text('Candidate pipeline: Applied -> Screening -> Tech Interview -> Offer -> Hired', style: AppTypography.bodySmall),
                ],
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                decoration: BoxDecoration(color: AppColors.surfaceElevated, borderRadius: BorderRadius.circular(6)),
                child: Text('${_jobApplications.length} candidates', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
              ),
            ],
          ),
          const SizedBox(height: 16),

          Expanded(
            child: ListView.separated(
              itemCount: _jobApplications.length,
              separatorBuilder: (_, _) => const SizedBox(height: 12),
              itemBuilder: (context, index) {
                final job = _jobApplications[index];
                return Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(10),
                    border: Border.all(color: AppColors.border),
                  ),
                  child: Row(
                    children: [
                      Container(
                        width: 48,
                        height: 48,
                        decoration: BoxDecoration(
                          color: AppColors.primaryGlow,
                          borderRadius: BorderRadius.circular(8),
                          border: Border.all(color: AppColors.primaryHover),
                        ),
                        child: Center(
                          child: Text(
                            '${job.matchScore}%',
                            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13, color: AppColors.primaryHover),
                          ),
                        ),
                      ),
                      const SizedBox(width: 16),
                      Expanded(
                        flex: 3,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(job.candidateName, style: AppTypography.h3.copyWith(fontSize: 14, color: AppColors.textPrimary)),
                            const SizedBox(height: 2),
                            Text('${job.positionApplied} • ${job.department}', style: AppTypography.bodySmall),
                            Text('Applied: ${job.appliedDate} • Expected: R\$ ${job.expectedSalary.toStringAsFixed(2)}', style: AppTypography.caption),
                          ],
                        ),
                      ),
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                        decoration: BoxDecoration(
                          color: AppColors.surfaceElevated,
                          borderRadius: BorderRadius.circular(6),
                          border: Border.all(color: AppColors.border),
                        ),
                        child: Text(job.stage, style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                      ),
                      const SizedBox(width: 14),
                      ElevatedButton(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: canManageRecruitment ? AppColors.primary : AppColors.textDisabled,
                          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
                        ),
                        onPressed: canManageRecruitment
                            ? () {
                                ScaffoldMessenger.of(context).showSnackBar(
                                  SnackBar(content: Text('Offer extended to ${job.candidateName}!')),
                                );
                              }
                            : null,
                        child: const Text('Advance Candidate', style: TextStyle(color: Colors.white, fontSize: 12)),
                      ),
                    ],
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildDepartmentDistributionBar(bool isDark) {
    final depts = [
      ('Engineering', const Color(0xFF3B82F6)),
      ('Logistics', const Color(0xFF10B981)),
      ('Finance', const Color(0xFFF59E0B)),
      ('Human Resources', const Color(0xFFEC4899)),
      ('Invoicing', const Color(0xFF8B5CF6)),
      ('Warehousing', const Color(0xFF06B6D4)),
    ];

    final total = _collaborators.isEmpty ? 1 : _collaborators.length;

    return Container(
      padding: const EdgeInsets.all(16),
      margin: const EdgeInsets.only(bottom: 16),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text(
                'Departmental Headcount Allocation & Capacity',
                style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, letterSpacing: 0.5, color: AppColors.textPrimary),
              ),
              Text(
                '${_collaborators.length} active headcount',
                style: AppTypography.caption.copyWith(color: AppColors.textMuted),
              ),
            ],
          ),
          const SizedBox(height: 12),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: SizedBox(
              height: 10,
              child: Row(
                children: depts.map((d) {
                  final count = _collaborators.where((c) => c.department == d.$1).length;
                  if (count == 0) return const SizedBox.shrink();
                  final flex = count;
                  return Expanded(
                    flex: flex,
                    child: Container(
                      color: d.$2,
                      margin: const EdgeInsets.symmetric(horizontal: 0.5),
                    ),
                  );
                }).toList(),
              ),
            ),
          ),
          const SizedBox(height: 12),
          Wrap(
            spacing: 14,
            runSpacing: 8,
            children: depts.map((d) {
              final count = _collaborators.where((c) => c.department == d.$1).length;
              final pct = ((count / total) * 100).toStringAsFixed(0);
              return Row(
                mainAxisSize: MainAxisSize.min,
                children: [
                  Container(
                    width: 8,
                    height: 8,
                    decoration: BoxDecoration(color: d.$2, shape: BoxShape.circle),
                  ),
                  const SizedBox(width: 6),
                  Text(
                    '${d.$1}: ',
                    style: AppTypography.caption.copyWith(color: AppColors.textSecondary, fontWeight: FontWeight.w500),
                  ),
                  Text(
                    '$count ($pct%)',
                    style: AppTypography.caption.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold),
                  ),
                ],
              );
            }).toList(),
          ),
        ],
      ),
    );
  }
}
