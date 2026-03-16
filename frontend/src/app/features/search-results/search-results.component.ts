import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { PropertyService, Property } from '../../core/services/property.service';

@Component({
  selector: 'app-search-results',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './search-results.component.html',
  styleUrls: ['./search-results.component.css']
})
export class SearchResultsComponent implements OnInit {
  properties: Property[] = [];
  query: string = '';

  constructor(
    private route: ActivatedRoute,
    private propertyService: PropertyService
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.query = params['q'] || 'Malibu';
      
      this.propertyService.getAllProperties(this.query).subscribe({
        next: (data) => {
          this.properties = data;
          if (this.properties.length === 0) {
            this.mockData();
          }
        },
        error: () => this.mockData()
      });
    });
  }

  mockData() {
    this.properties = [
       {
            id: 1,
            title: "Modern beachfront villa with private pool",
            description: "A beautiful property...",
            location: this.query,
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
              { id: 1, imageUrl: "https://images.unsplash.com/photo-1499793983690-e29da59ef1c2?ixlib=rb-4.0.3", isPrimary: true }
            ]
       }
    ];
  }

  getPrimaryImage(property: Property): string | null {
    if (!property.images || property.images.length === 0) return null;
    const primary = property.images.find(img => img.isPrimary);
    return primary ? primary.imageUrl : property.images[0].imageUrl;
  }
}
