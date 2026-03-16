import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { PropertyService, Property } from '../../core/services/property.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  properties: Property[] = [];
  categories: string[] = [
    'Amazing pools', 'Beachfront', 'Cabins', 'OMG!', 
    'Tiny homes', 'Castles', 'Campers', 'Arctic',
    'Design', 'Caves', 'Surfing', 'Golfing'
  ];

  constructor(private propertyService: PropertyService) {}

  ngOnInit(): void {
    this.propertyService.getAllProperties().subscribe({
      next: (data) => {
        this.properties = data;
        // If DB is empty, let's inject a mock one for demonstration of the UI
        if (this.properties.length === 0) {
          this.properties.push({
            id: 1,
            title: "Modern beachfront villa with private pool",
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
            images: [
              { id: 1, imageUrl: "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?ixlib=rb-4.0.3&auto=format&fit=crop&w=1769&q=80", isPrimary: true }
            ]
          });
        }
      },
      error: (err) => {
        console.error('Error fetching properties', err);
      }
    });
  }

  getPrimaryImage(property: Property): string | null {
    if (!property.images || property.images.length === 0) return null;
    const primary = property.images.find(img => img.isPrimary);
    return primary ? primary.imageUrl : property.images[0].imageUrl;
  }

  filterByCategory(category: string) {
    console.log('Filtering by category:', category);
    this.propertyService.getAllProperties(undefined, category).subscribe(data => {
      this.properties = data;
    });
  }
}
