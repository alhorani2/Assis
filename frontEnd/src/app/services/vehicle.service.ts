import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { VehicleMake, VehicleModel, VehicleType } from '../models/vehicle.model';

@Injectable({
  providedIn: 'root'
})
export class VehicleService {
  private apiUrl = '/api/Vehicles';

  constructor(private http: HttpClient) {}

  getMakes(search?: string, limit: number = 50): Observable<VehicleMake[]> {
    let params = new HttpParams().set('limit', limit);

    if (search && search.trim()) {
      params = params.set('search', search.trim());
    }

    return this.http.get<VehicleMake[]>(`${this.apiUrl}/AllMakes`, { params });
  }

  getVehicleTypes(makeId: number): Observable<VehicleType[]> {
    const params = new HttpParams().set('makeId', makeId);
    return this.http.get<VehicleType[]>(`${this.apiUrl}/GetVehicleTypes`, { params });
  }

  getModels(makeId: number, year: number, vehicleType?: string): Observable<VehicleModel[]> {
    let params = new HttpParams()
      .set('makeId', makeId)
      .set('year', year);

    if (vehicleType && vehicleType.trim()) {
      params = params.set('vehicleType', vehicleType.trim());
    }

    return this.http.get<VehicleModel[]>(`${this.apiUrl}/GetModels`, { params });
  }
}
