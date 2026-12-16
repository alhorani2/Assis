export interface VehicleMake {
  makeId: number;
  makeName: string;
}

export interface VehicleType {
  vehicleTypeId: number;
  vehicleTypeName: string;
}

export interface VehicleModel {
  makeId: number;
  makeName: string;
  modelId: number;
  modelName: string;
  vehicleTypeId?: number;
  vehicleTypeName?: string;
}
