export interface SimulatedStockItem {
  sku: string;
  name: string;
  brand: string;
  supplier: string;
  category: string;
  availableQuantity: number;
  reservedQuantity: number;
  minimumSafetyStock: number;
  unitCostBrl: number;
  warehouseSector: string;
}

export interface RestockOrderEvent {
  orderId: string;
  orderCode: string;
  supplierName: string;
  supplierCnpj: string;
  itemsCount: number;
  totalCostBrl: number;
  status: 'PROPOSED' | 'APPROVED' | 'IN_TRANSIT' | 'RECEIVED';
  createdAt: string;
}

export class StockSimulator {
  private totalGeneratedUnits = 0;
  private totalProcurementValueBrl = 0;
  private restockHistory: RestockOrderEvent[] = [];

  public readonly catalog: SimulatedStockItem[] = [
    {
      sku: 'SKU-SRV-R760',
      name: 'Dell PowerEdge R760 2U Dual Xeon Silver 4410Y',
      brand: 'Dell Technologies',
      supplier: 'Dell Enterprise Solutions Brasil',
      category: 'Enterprise Servers',
      availableQuantity: 18,
      reservedQuantity: 4,
      minimumSafetyStock: 10,
      unitCostBrl: 38500.00,
      warehouseSector: 'RACK-A1-04'
    },
    {
      sku: 'SKU-NET-C9300',
      name: 'Cisco Catalyst 9300 48-Port PoE+ Layer 3 Switch',
      brand: 'Cisco Systems',
      supplier: 'Cisco Systems do Brasil Ltda',
      category: 'Networking Core',
      availableQuantity: 24,
      reservedQuantity: 6,
      minimumSafetyStock: 15,
      unitCostBrl: 16800.00,
      warehouseSector: 'RACK-B2-11'
    },
    {
      sku: 'SKU-MEM-DDR5-64',
      name: 'Kingston Server Premier 64GB DDR5 5600MHz ECC Reg',
      brand: 'Kingston Technology',
      supplier: 'Kingston Technology Latin America',
      category: 'Server Memory',
      availableQuantity: 140,
      reservedQuantity: 28,
      minimumSafetyStock: 50,
      unitCostBrl: 1450.00,
      warehouseSector: 'DRAWER-C3-02'
    },
    {
      sku: 'SKU-PWR-UPS-3000',
      name: 'Schneider APC Smart-UPS RT 3000VA 230V On-Line',
      brand: 'Schneider Electric',
      supplier: 'Schneider Electric Brasil',
      category: 'Power Infrastructure',
      availableQuantity: 12,
      reservedQuantity: 2,
      minimumSafetyStock: 8,
      unitCostBrl: 8900.00,
      warehouseSector: 'BAY-D1-PALLET'
    },
    {
      sku: 'SKU-MBL-TC58',
      name: 'Zebra TC58 Rugged Mobile Computer 5G SE5500',
      brand: 'Zebra Technologies',
      supplier: 'Zebra Latin America Distribution',
      category: 'Courier Cockpit Hardware',
      availableQuantity: 32,
      reservedQuantity: 5,
      minimumSafetyStock: 20,
      unitCostBrl: 4200.00,
      warehouseSector: 'SECURE-LOCKER-01'
    }
  ];

  public tick(): RestockOrderEvent | null {
    // Randomly pick a catalog item needing replenishment
    const item = this.catalog[Math.floor(Math.random() * this.catalog.length)];
    const inboundUnits = Math.floor(Math.random() * 15) + 5;

    item.availableQuantity += inboundUnits;
    this.totalGeneratedUnits += inboundUnits;

    const totalCost = inboundUnits * item.unitCostBrl;
    this.totalProcurementValueBrl += totalCost;

    const event: RestockOrderEvent = {
      orderId: `ro-twin-${Date.now()}`,
      orderCode: `RO-TWIN-${Math.floor(1000 + Math.random() * 9000)}`,
      supplierName: item.supplier,
      supplierCnpj: '01.077.947/0001-92',
      itemsCount: inboundUnits,
      totalCostBrl: totalCost,
      status: 'APPROVED',
      createdAt: new Date().toISOString()
    };

    this.restockHistory.unshift(event);
    if (this.restockHistory.length > 50) {
      this.restockHistory.pop();
    }

    return event;
  }

  public seedStockBurst(unitsMultiplier: number = 1): { addedUnits: number; totalCostBrl: number } {
    let addedUnits = 0;
    let totalCost = 0;

    for (const item of this.catalog) {
      const units = Math.floor(10 * unitsMultiplier);
      item.availableQuantity += units;
      addedUnits += units;
      totalCost += units * item.unitCostBrl;
    }

    this.totalGeneratedUnits += addedUnits;
    this.totalProcurementValueBrl += totalCost;

    const event: RestockOrderEvent = {
      orderId: `ro-burst-${Date.now()}`,
      orderCode: `RO-BURST-${Math.floor(1000 + Math.random() * 9000)}`,
      supplierName: 'Consolidated National Suppliers Hub',
      supplierCnpj: '12.345.678/0001-90',
      itemsCount: addedUnits,
      totalCostBrl: totalCost,
      status: 'RECEIVED',
      createdAt: new Date().toISOString()
    };
    this.restockHistory.unshift(event);

    return { addedUnits, totalCostBrl: totalCost };
  }

  public getSummary() {
    const totalInventoryCount = this.catalog.reduce((acc, c) => acc + c.availableQuantity, 0);
    const totalInventoryValueBrl = this.catalog.reduce((acc, c) => acc + (c.availableQuantity * c.unitCostBrl), 0);

    return {
      totalGeneratedUnits: this.totalGeneratedUnits,
      totalProcurementValueBrl: this.totalProcurementValueBrl,
      currentInventoryUnits: totalInventoryCount,
      currentInventoryValueBrl: totalInventoryValueBrl,
      catalogItemsCount: this.catalog.length,
      recentRestockOrders: this.restockHistory.slice(0, 5)
    };
  }
}
