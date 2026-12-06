export type SagaStage =
  | 'CART_CHECKOUT'
  | 'STOCK_RESERVED'
  | 'PAYMENT_AUTHORIZED'
  | 'FISCAL_NFE_EMITTED'
  | 'COURIER_DISPATCHED'
  | 'DELIVERED_PIN';

export interface SimulatedOrderSaga {
  orderId: string;
  orderNumber: string;
  customerName: string;
  customerDocument: string;
  destinationDistrict: string;
  totalBrl: number;
  currentStage: SagaStage;
  verificationPin: string;
  createdAt: string;
  updatedAt: string;
}

export class SagaSimulator {
  private activeOrders: SimulatedOrderSaga[] = [];
  private completedOrdersCount = 0;
  private totalDispatchedOrders = 0;

  private readonly customerNames = [
    'Mariana Bittencourt',
    'Rodrigo Albuquerque',
    'Beatriz Siqueira',
    'Gabriel Fontes',
    'Camila Nogueira',
    'Lucas Evangelista'
  ];

  private readonly districts = [
    'Bela Vista (Paulista)',
    'Jardins (Oscar Freire)',
    'Itaim Bibi (Faria Lima)',
    'Brooklin (Berrini)',
    'Pinheiros',
    'Moema'
  ];

  public tick(): SimulatedOrderSaga | null {
    // 1. Advance existing orders through stages
    for (const order of this.activeOrders) {
      if (order.currentStage === 'CART_CHECKOUT') {
        order.currentStage = 'STOCK_RESERVED';
        order.updatedAt = new Date().toISOString();
      } else if (order.currentStage === 'STOCK_RESERVED') {
        order.currentStage = 'PAYMENT_AUTHORIZED';
        order.updatedAt = new Date().toISOString();
      } else if (order.currentStage === 'PAYMENT_AUTHORIZED') {
        order.currentStage = 'FISCAL_NFE_EMITTED';
        order.updatedAt = new Date().toISOString();
      } else if (order.currentStage === 'FISCAL_NFE_EMITTED') {
        order.currentStage = 'COURIER_DISPATCHED';
        order.updatedAt = new Date().toISOString();
      } else if (order.currentStage === 'COURIER_DISPATCHED') {
        order.currentStage = 'DELIVERED_PIN';
        order.updatedAt = new Date().toISOString();
        this.completedOrdersCount++;
      }
    }

    // Remove completed orders older than 5 minutes
    this.activeOrders = this.activeOrders.filter(
      (o) => o.currentStage !== 'DELIVERED_PIN' || Math.random() > 0.4
    );

    // 2. Conditionally spawn a new order (up to 8 concurrent)
    if (this.activeOrders.length < 8 && Math.random() > 0.3) {
      const customer = this.customerNames[Math.floor(Math.random() * this.customerNames.length)];
      const district = this.districts[Math.floor(Math.random() * this.districts.length)];
      const orderNum = `ORD-TWIN-${Math.floor(1000 + Math.random() * 9000)}`;
      const pin = Math.floor(100000 + Math.random() * 900000).toString();

      const newOrder: SimulatedOrderSaga = {
        orderId: `ord-${Date.now()}`,
        orderNumber: orderNum,
        customerName: customer,
        customerDocument: '312.456.789-01',
        destinationDistrict: district,
        totalBrl: Math.round((800 + Math.random() * 8500) * 100) / 100,
        currentStage: 'CART_CHECKOUT',
        verificationPin: pin,
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString()
      };

      this.activeOrders.unshift(newOrder);
      this.totalDispatchedOrders++;
      return newOrder;
    }

    return null;
  }

  public getSummary() {
    return {
      activeOrdersCount: this.activeOrders.length,
      completedOrdersCount: this.completedOrdersCount,
      totalDispatchedOrders: this.totalDispatchedOrders,
      activeOrders: this.activeOrders.slice(0, 5)
    };
  }
}
