export interface GeoPoint3D {
  name: string;
  lat: number;
  lng: number;
  altitudeMeters: number;
  speedLimitKmh: number;
  isStop: boolean;
  recipient?: string;
  address?: string;
}

export interface TelemetryPacket {
  packetId: string;
  sequenceNumber: number;
  timestamp: string;
  carrierName: string;
  carrierKey: string;
  vehiclePlate: string;
  vehicleModel: string;
  courierId: string;
  courierName: string;
  lat: number;
  lng: number;
  altitudeMeters: number;
  speedKmh: number;
  headingDegrees: number;
  batteryPercentage: number;
  currentSegment: string;
  nearestStop: string;
  distanceToNextStopMeters: number;
  estimatedArrivalSeconds: number;
  odometerKm: number;
  isSimulated: boolean;
}

interface CarrierFleetVehicle {
  carrierKey: string;
  carrierName: string;
  vehiclePlate: string;
  vehicleModel: string;
  courierId: string;
  courierName: string;
  waypoints: GeoPoint3D[];
  currentWayIndex: number;
  progressOnSegment: number;
  battery: number;
  odometer: number;
  currentSpeed: number;
  currentHeading: number;
  lastPacket: TelemetryPacket | null;
}

export class CarrierSimulator {
  private sequence = 0;
  private totalPacketsEmitted = 0;
  private vehicles: Map<string, CarrierFleetVehicle> = new Map();

  constructor() {
    this.initFleet();
  }

  private initFleet() {
    // 1. Loggi Express Direct (Corredor Paulista / MASP)
    this.vehicles.set('loggi', {
      carrierKey: 'loggi',
      carrierName: 'Loggi Express Direct',
      vehiclePlate: 'BRA-2E19',
      vehicleModel: 'Mercedes-Benz Sprinter 416 CDI',
      courierId: 'col-04',
      courierName: 'Carlos Lima',
      currentWayIndex: 0,
      progressOnSegment: 0.15,
      battery: 98.4,
      odometer: 1420.5,
      currentSpeed: 38.5,
      currentHeading: 215,
      lastPacket: null,
      waypoints: [
        {
          name: 'Distribution Hub CD-01',
          lat: -23.5489,
          lng: -46.6125,
          altitudeMeters: 742,
          speedLimitKmh: 40,
          isStop: true,
          address: 'Av. do Estado 4500, Mooca, São Paulo - SP',
          recipient: 'CD Mega-Hub Mooca'
        },
        {
          name: 'Avenida do Estado Corridor',
          lat: -23.5580,
          lng: -46.6260,
          altitudeMeters: 748,
          speedLimitKmh: 60,
          isStop: false,
        },
        {
          name: 'Avenida 23 de Maio Expressway',
          lat: -23.5650,
          lng: -46.6380,
          altitudeMeters: 765,
          speedLimitKmh: 70,
          isStop: false,
        },
        {
          name: 'MASP / Av. Paulista 1578',
          lat: -23.5614,
          lng: -46.6560,
          altitudeMeters: 825,
          speedLimitKmh: 50,
          isStop: true,
          address: 'Av. Paulista 1578, Bela Vista, São Paulo - SP',
          recipient: 'Gabriel Fontes'
        },
      ]
    });

    // 2. Total Express SP Priority (Corredor Campinas -> Faria Lima)
    this.vehicles.set('total', {
      carrierKey: 'total',
      carrierName: 'Total Express SP Priority',
      vehiclePlate: 'SP-7F42',
      vehicleModel: 'Iveco Daily 35S14 Direct',
      courierId: 'bb0e39b8-7c85-4a9d-bf2c-cdf48e71662c',
      courierName: 'Marcos Silva',
      currentWayIndex: 0,
      progressOnSegment: 0.45,
      battery: 94.2,
      odometer: 2890.3,
      currentSpeed: 62.0,
      currentHeading: 175,
      lastPacket: null,
      waypoints: [
        {
          name: 'CD Regional Campinas CD-02',
          lat: -22.9099,
          lng: -47.0626,
          altitudeMeters: 685,
          speedLimitKmh: 50,
          isStop: true,
          address: 'Rod. Anhanguera km 98, Campinas - SP',
          recipient: 'Hub Regional Campinas'
        },
        {
          name: 'Rodovia Anhanguera Express',
          lat: -23.4750,
          lng: -46.7820,
          altitudeMeters: 720,
          speedLimitKmh: 90,
          isStop: false,
        },
        {
          name: 'Consolação Transit Corridor',
          lat: -23.5180,
          lng: -46.7010,
          altitudeMeters: 760,
          speedLimitKmh: 60,
          isStop: false,
        },
        {
          name: 'Faria Lima Financial Tower',
          lat: -23.5860,
          lng: -46.6820,
          altitudeMeters: 752,
          speedLimitKmh: 45,
          isStop: true,
          address: 'Av. Brigadeiro Faria Lima 3477, Itaim Bibi, São Paulo - SP',
          recipient: 'Mariana Vasconcellos'
        },
      ]
    });

    // 3. Sequoia Cargo Intermodal (Corredor GRU -> Berrini WTC)
    this.vehicles.set('sequoia', {
      carrierKey: 'sequoia',
      carrierName: 'Sequoia Cargo Intermodal',
      vehiclePlate: 'BR-9K88',
      vehicleModel: 'Volvo FH 540 Intermodal',
      courierId: 'a51dd9db-4597-4ad3-a750-a0d1bfcd3ff5',
      courierName: 'Renata Souza',
      currentWayIndex: 0,
      progressOnSegment: 0.10,
      battery: 99.1,
      odometer: 5410.8,
      currentSpeed: 42.0,
      currentHeading: 190,
      lastPacket: null,
      waypoints: [
        {
          name: 'Terminal Aéreo GRU CD-03',
          lat: -23.4356,
          lng: -46.4731,
          altitudeMeters: 750,
          speedLimitKmh: 50,
          isStop: true,
          address: 'Rodovia Hélio Smidt 1000, Guarulhos - SP',
          recipient: 'Air Cargo Terminal GRU'
        },
        {
          name: 'Rodovia Presidente Dutra',
          lat: -23.4900,
          lng: -46.5400,
          altitudeMeters: 740,
          speedLimitKmh: 80,
          isStop: false,
        },
        {
          name: 'Mooca Intermodal Terminal',
          lat: -23.5489,
          lng: -46.6125,
          altitudeMeters: 745,
          speedLimitKmh: 55,
          isStop: false,
        },
        {
          name: 'Vila Olímpia Expressway',
          lat: -23.5930,
          lng: -46.6920,
          altitudeMeters: 746,
          speedLimitKmh: 60,
          isStop: false,
        },
        {
          name: 'Berrini WTC Skyscraper',
          lat: -23.6020,
          lng: -46.6970,
          altitudeMeters: 740,
          speedLimitKmh: 40,
          isStop: true,
          address: 'Av. Eng. Luís Carlos Berrini 105, Cidade Monções, São Paulo - SP',
          recipient: 'Rodrigo Albuquerque'
        },
      ]
    });
  }

  public tick(multiplier: number = 1.0): TelemetryPacket {
    this.sequence++;
    this.totalPacketsEmitted++;

    let primaryPacket: TelemetryPacket | null = null;

    for (const [key, vehicle] of this.vehicles) {
      const waypoints = vehicle.waypoints;
      const from = waypoints[vehicle.currentWayIndex];
      const nextIndex = (vehicle.currentWayIndex + 1) % waypoints.length;
      const to = waypoints[nextIndex];

      const step = 0.035 * multiplier;
      vehicle.progressOnSegment += step;

      if (vehicle.progressOnSegment >= 1.0) {
        vehicle.progressOnSegment = 0.0;
        vehicle.currentWayIndex = nextIndex;
      }

      const t = vehicle.progressOnSegment;
      const lat = from.lat + (to.lat - from.lat) * t;
      const lng = from.lng + (to.lng - from.lng) * t;
      const altitudeMeters = Math.round(from.altitudeMeters + (to.altitudeMeters - from.altitudeMeters) * t);

      const dLng = to.lng - from.lng;
      const dLat = to.lat - from.lat;
      let rad = Math.atan2(dLng, dLat);
      let deg = (rad * 180) / Math.PI;
      if (deg < 0) deg += 360;
      vehicle.currentHeading = Math.round(deg);

      const baseSpeed = Math.min(from.speedLimitKmh, to.speedLimitKmh);
      const speedCurve = Math.sin(t * Math.PI);
      vehicle.currentSpeed = Math.round(Math.max(15, baseSpeed * (0.45 + 0.55 * speedCurve)));

      vehicle.battery = Math.max(15, Number((vehicle.battery - 0.004 * multiplier).toFixed(2)));
      vehicle.odometer = Number((vehicle.odometer + (vehicle.currentSpeed / 3600) * 1.2 * multiplier).toFixed(2));

      const distanceToNextStopMeters = Math.round(
        this.calculateDistanceMeters(lat, lng, to.lat, to.lng)
      );
      const estimatedArrivalSeconds = Math.round(
        distanceToNextStopMeters / Math.max(1, (vehicle.currentSpeed * 1000) / 3600)
      );

      const packet: TelemetryPacket = {
        packetId: `PKT-${Date.now()}-${key.toUpperCase()}-${this.sequence.toString().padStart(4, '0')}`,
        sequenceNumber: this.sequence,
        timestamp: new Date().toISOString(),
        carrierName: vehicle.carrierName,
        carrierKey: vehicle.carrierKey,
        vehiclePlate: vehicle.vehiclePlate,
        vehicleModel: vehicle.vehicleModel,
        courierId: vehicle.courierId,
        courierName: vehicle.courierName,
        lat: Number(lat.toFixed(6)),
        lng: Number(lng.toFixed(6)),
        altitudeMeters,
        speedKmh: vehicle.currentSpeed,
        headingDegrees: vehicle.currentHeading,
        batteryPercentage: vehicle.battery,
        currentSegment: `${from.name} -> ${to.name}`,
        nearestStop: to.isStop ? to.name : from.name,
        distanceToNextStopMeters,
        estimatedArrivalSeconds,
        odometerKm: vehicle.odometer,
        isSimulated: true
      };

      vehicle.lastPacket = packet;

      if (!primaryPacket || key === 'loggi') {
        primaryPacket = packet;
      }
    }

    return primaryPacket!;
  }

  public getLastPacket(): TelemetryPacket {
    const loggi = this.vehicles.get('loggi');
    if (!loggi || !loggi.lastPacket) {
      return this.tick(1.0);
    }
    return loggi.lastPacket;
  }

  public getAllPackets(): Record<string, TelemetryPacket> {
    const result: Record<string, TelemetryPacket> = {};
    for (const [key, vehicle] of this.vehicles) {
      if (vehicle.lastPacket) {
        result[key] = vehicle.lastPacket;
      }
    }
    if (Object.keys(result).length === 0) {
      this.tick(1.0);
      for (const [key, vehicle] of this.vehicles) {
        if (vehicle.lastPacket) result[key] = vehicle.lastPacket;
      }
    }
    return result;
  }

  public getTotalPacketsEmitted(): number {
    return this.totalPacketsEmitted;
  }

  private calculateDistanceMeters(lat1: number, lon1: number, lat2: number, lon2: number): number {
    const R = 6371e3; // metres
    const φ1 = (lat1 * Math.PI) / 180;
    const φ2 = (lat2 * Math.PI) / 180;
    const Δφ = ((lat2 - lat1) * Math.PI) / 180;
    const Δλ = ((lon2 - lon1) * Math.PI) / 180;

    const a =
      Math.sin(Δφ / 2) * Math.sin(Δφ / 2) +
      Math.cos(φ1) * Math.cos(φ2) * Math.sin(Δλ / 2) * Math.sin(Δλ / 2);
    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

    return R * c;
  }
}
