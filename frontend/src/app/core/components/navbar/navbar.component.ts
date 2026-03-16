import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {
  onSearchClick() {
    alert('Search modal coming soon!');
  }

  toggleProfileMenu() {
    alert('Profile menu coming soon! Please use the Dashboard link for now.');
  }
}
