import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { VehicleService } from './services/vehicle.service';
import { VehicleMake, VehicleModel, VehicleType } from './models/vehicle.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  makes: VehicleMake[] = [];
  vehicleTypes: VehicleType[] = [];
  models: VehicleModel[] = [];

  makeSearchText = '';
  showMakeDropdown = false;
  private searchTimer: ReturnType<typeof setTimeout> | null = null;

  selectedMakeId: number | null = null;
  selectedVehicleType = '';
  year = new Date().getFullYear();

  loadingMakes = false;
  loadingTypes = false;
  loadingModels = false;
  errorMessage = '';

  constructor(private vehicleService: VehicleService) {}

  ngOnInit(): void {
    this.loadMakes();
  }

  loadMakes(autoSelectFirst: boolean = true): void {
    this.loadingMakes = true;
    this.errorMessage = '';

    this.vehicleService.getMakes(this.makeSearchText, 50).subscribe({
      next: (data) => {
        this.makes = data;
        this.loadingMakes = false;

        if (autoSelectFirst && this.makes.length > 0 && !this.selectedMakeId) {
          this.selectMake(this.makes[0]);
        }
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'Failed to load vehicle makes.';
        this.loadingMakes = false;
      }
    });
  }

  onMakeSearchInput(): void {
    this.showMakeDropdown = true;
    this.selectedMakeId = null;
    this.vehicleTypes = [];
    this.models = [];
    this.selectedVehicleType = '';

    if (this.searchTimer) {
      clearTimeout(this.searchTimer);
    }

    this.searchTimer = setTimeout(() => {
      this.loadMakes(false);
    }, 300);
  }

  onMakeBlur(): void {
    this.showMakeDropdown = false;
  }

  selectMake(make: VehicleMake): void {
    this.selectedMakeId = make.makeId;
    this.makeSearchText = make.makeName;
    this.showMakeDropdown = false;
    this.onMakeChange();
  }

  onMakeChange(): void {
    this.vehicleTypes = [];
    this.models = [];
    this.selectedVehicleType = '';

    if (!this.selectedMakeId) {
      return;
    }

    this.loadingTypes = true;
    this.errorMessage = '';

    this.vehicleService.getVehicleTypes(this.selectedMakeId).subscribe({
      next: (data) => {
        this.vehicleTypes = data;
        this.loadingTypes = false;
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'Failed to load vehicle types.';
        this.loadingTypes = false;
      }
    });
  }

  loadModels(): void {
    if (!this.selectedMakeId || !this.year) {
      this.errorMessage = 'Please select a make and enter a valid year.';
      return;
    }

    this.loadingModels = true;
    this.errorMessage = '';

    this.vehicleService.getModels(this.selectedMakeId, this.year, this.selectedVehicleType).subscribe({
      next: (data) => {
        this.models = data;
        this.loadingModels = false;
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = 'Failed to load vehicle models.';
        this.loadingModels = false;
      }
    });
  }
}
