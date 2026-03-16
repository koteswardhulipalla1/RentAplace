import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { PropertyService, Property } from '../../core/services/property.service';

@Component({
  selector: 'app-property-details',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './property-details.component.html',
  styleUrls: ['./property-details.component.css']
})
export class PropertyDetailsComponent implements OnInit {
  property: Property | null = null;
  loading: boolean = true;
  mockImages: string[] = [
    "https://images.unsplash.com/photo-1600596542815-ffad4c1539a9?ixlib=rb-4.0.3&auto=format&fit=crop&w=1775&q=80",
    "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?ixlib=rb-4.0.3&auto=format&fit=crop&w=1770&q=80",
    "https://images.unsplash.com/photo-1600566753190-17f0baa2a6c3?ixlib=rb-4.0.3&auto=format&fit=crop&w=1770&q=80",
    "https://images.unsplash.com/photo-1600607687939-ce8a6c25118c?ixlib=rb-4.0.3&auto=format&fit=crop&w=1753&q=80",
    "https://images.unsplash.com/photo-1600566753086-00f18efc2291?ixlib=rb-4.0.3&auto=format&fit=crop&w=1770&q=80"
  ];

  constructor(
    private route: ActivatedRoute,
    private propertyService: PropertyService
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.propertyService.getProperty(+idParam).subscribe({
        next: (data) => {
          this.property = data;
          this.loading = false;
        },
        error: (err) => {
          console.error(err);
          // Mock data for UI demonstration if backend fails/empty
          this.property = {
            id: +idParam,
            title: "Modern beachfront villa with private pool",
            description: "A beautiful property with amazing views, perfect for a family vacation. Features a private pool, direct beach access, and a fully equipped kitchen. Enjoy the sunset from the spacious balcony.",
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
            images: []
          };
          this.loading = false;
        }
      });
    }
  }

  getImagesToDisplay(): string[] {
    if (this.property && this.property.images && this.property.images.length >= 4) {
      return this.property.images.map(img => img.imageUrl);
    }
    return this.mockImages;
  }

  onReserve() {
    alert('Reservation request sent! Our owner will review it shortly.');
  }
}
