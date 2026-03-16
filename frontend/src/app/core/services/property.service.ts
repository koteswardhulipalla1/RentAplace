import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PropertyImage {
  id: number;
  imageUrl: string;
  isPrimary: boolean;
}

export interface Property {
  id: number;
  title: string;
  description: string;
  location: string;
  propertyType: string;
  pricePerNight: number;
  maxGuests: number;
  bedrooms: number;
  bathrooms: number;
  hasPool: boolean;
  hasWiFi: boolean;
  hasKitchen: boolean;
  hasParking: boolean;
  hasAirConditioning: boolean;
  category: string;
  rating: number;
  images: PropertyImage[];
}

@Injectable({
  providedIn: 'root'
})
export class PropertyService {
  private apiUrl = 'http://localhost:5123/api/property'; 

  constructor(private http: HttpClient) { }

  getAllProperties(location?: string, type?: string): Observable<Property[]> {
    let url = this.apiUrl;
    let params = [];
    if (location) params.push(`location=${location}`);
    if (type) params.push(`type=${type}`);
    
    if (params.length > 0) {
      url += '?' + params.join('&');
    }
    
    return this.http.get<Property[]>(url);
  }

  getProperty(id: number): Observable<Property> {
    return this.http.get<Property>(`${this.apiUrl}/${id}`);
  }
}
