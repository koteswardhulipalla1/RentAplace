import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PropertyService, Property } from '../../core/services/property.service';

@Component({
  selector: 'app-owner-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './owner-dashboard.component.html',
  styleUrls: ['./owner-dashboard.component.css']
})
export class OwnerDashboardComponent implements OnInit {
  activeTab: string = 'properties'; // properties, reservations, messages
  myProperties: Property[] = [];

  constructor(private propertyService: PropertyService) {}

  ngOnInit(): void {
    // In a real app we'd fetch properties belonging to this owner
    // For now we get some mock data
    this.myProperties = [
      {
        id: 1,
        title: "Modern beachfront villa",
        description: "A beautiful property...",
        location: "Malibu, California",
        propertyType: "villa",
        pricePerNight: 450,
        maxGuests: 6,
        bedrooms: 3,
        bathrooms: 2,
        hasPool: true,
        hasWiFi: true,
        hasKitchen: true,
        hasParking: true,
        hasAirConditioning: true,
        category: "Beachfront",
        rating: 4.96,
        images: [{ id: 1, imageUrl: "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?ixlib=rb-4.0.3", isPrimary: true }]
      }
    ];
  }

  setTab(tab: string) {
    this.activeTab = tab;
  }

  onAddProperty() {
    alert('Add property form coming soon!');
  }

  onEditProperty(id: number) {
    alert('Edit property form for ID: ' + id + ' coming soon!');
  }

  onDeleteProperty(id: number) {
    if(confirm('Are you sure you want to delete this property?')) {
      alert('Property ' + id + ' deleted (locally mocked).');
    }
  }
}
