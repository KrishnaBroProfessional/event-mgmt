import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './api.service';
import { BookingItem, EventItem } from './models';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  protected activeSection: 'events' | 'bookings' | 'auth' = 'events';
  protected authMode: 'login' | 'register' = 'login';
  protected auth = {
    username: '',
    password: '',
    role: 'Attendee'
  };

  protected search = {
    q: '',
    location: ''
  };

  protected eventForm = {
    title: '',
    date: '',
    location: '',
    description: '',
    capacity: 100
  };

  protected bookingTickets = 1;
  protected events: EventItem[] = [];
  protected myBookings: BookingItem[] = [];
  protected message = '';
  protected error = '';
  protected loadingEvents = false;
  protected loadingBookings = false;

  private token = '';
  protected currentUser: { username: string; role: string } | null = null;

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.restoreSession();
    this.loadEvents();
    if (this.currentUser) {
      this.loadMyBookings();
    }
  }

  private autoClear(): void {
    setTimeout(() => {
      this.message = '';
      this.error = '';
    }, 4000);
  }

  protected setSection(section: 'events' | 'bookings' | 'auth'): void {
    this.activeSection = section;
    this.message = '';
    this.error = '';
    if (section === 'bookings' && this.currentUser) {
      this.loadMyBookings();
    }
  }

  protected isPrivileged(): boolean {
    return this.currentUser?.role === 'Admin' || this.currentUser?.role === 'Organizer';
  }

  protected submitAuth(): void {
    this.message = '';
    this.error = '';

    if (!this.auth.username || !this.auth.password) {
      this.error = 'Username and password are required.';
      return;
    }

    if (this.authMode === 'register') {
      this.api.register(this.auth).subscribe({
        next: (res) => {
          this.handleAuthSuccess(res.token, res.username, res.role);
          this.message = 'Account created successfully!';
          this.autoClear();
        },
        error: (err) => {
          this.error = err?.error ?? 'Registration failed.';
        }
      });
      return;
    }

    this.api.login({ username: this.auth.username, password: this.auth.password }).subscribe({
      next: (res) => {
        this.handleAuthSuccess(res.token, res.username, res.role);
        this.message = `Welcome back, ${res.username}!`;
        this.autoClear();
      },
      error: (err) => {
        this.error = err?.error ?? 'Login failed.';
      }
    });
  }

  protected logout(): void {
    this.token = '';
    this.currentUser = null;
    this.myBookings = [];
    localStorage.removeItem('event_mgmt_token');
    localStorage.removeItem('event_mgmt_user');
    this.message = 'Signed out successfully.';
    this.activeSection = 'events';
    this.autoClear();
  }

  protected loadEvents(): void {
    this.loadingEvents = true;
    this.api.getEvents(this.search).subscribe({
      next: (items) => {
        this.events = items;
        this.loadingEvents = false;
      },
      error: (err) => {
        this.error = err?.error ?? 'Unable to load events.';
        this.loadingEvents = false;
      }
    });
  }

  protected createEvent(): void {
    if (!this.token) {
      this.error = 'Please login with Organizer or Admin role.';
      return;
    }

    this.api.createEvent(this.token, {
      title: this.eventForm.title,
      date: this.eventForm.date,
      location: this.eventForm.location,
      description: this.eventForm.description,
      capacity: this.eventForm.capacity
    }).subscribe({
      next: () => {
        this.message = 'Event published successfully.';
        this.error = '';
        this.eventForm = {
          title: '',
          date: '',
          location: '',
          description: '',
          capacity: 100
        };
        this.loadEvents();
        this.autoClear();
      },
      error: (err) => this.error = err?.error ?? 'Event creation failed.'
    });
  }

  protected deleteEvent(eventId: number): void {
    if (!this.token) {
      return;
    }

    this.api.deleteEvent(this.token, eventId).subscribe({
      next: () => {
        this.message = 'Event removed.';
        this.loadEvents();
        this.autoClear();
      },
      error: (err) => this.error = err?.error ?? 'Delete failed.'
    });
  }

  protected book(eventId: number): void {
    if (!this.token) {
      this.error = 'Please login to book events.';
      this.activeSection = 'auth';
      return;
    }

    this.api.createBooking(this.token, { eventId, tickets: this.bookingTickets }).subscribe({
      next: () => {
        this.message = 'Successfully booked! Check "My Bookings".';
        this.error = '';
        this.loadMyBookings();
        this.autoClear();
      },
      error: (err) => this.error = err?.error ?? 'Booking failed.'
    });
  }

  protected loadMyBookings(): void {
    if (!this.token) {
      return;
    }

    this.loadingBookings = true;
    this.api.myBookings(this.token).subscribe({
      next: (bookings) => {
        this.myBookings = bookings;
        this.loadingBookings = false;
      },
      error: () => {
        this.loadingBookings = false;
      }
    });
  }

  private handleAuthSuccess(token: string, username: string, role: string): void {
    this.token = token;
    this.currentUser = { username, role };
    localStorage.setItem('event_mgmt_token', token);
    localStorage.setItem('event_mgmt_user', JSON.stringify(this.currentUser));
    this.message = `Welcome ${username} (${role})`;
    this.error = '';
    this.loadMyBookings();
  }

  private restoreSession(): void {
    const token = localStorage.getItem('event_mgmt_token');
    const userRaw = localStorage.getItem('event_mgmt_user');
    if (!token || !userRaw) {
      return;
    }

    this.token = token;
    this.currentUser = JSON.parse(userRaw) as { username: string; role: string };
  }
}
