import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthResponse, BookingItem, EventItem } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = 'http://localhost:5209';

  constructor(private readonly http: HttpClient) {}

  register(payload: { username: string; password: string; role: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/register`, payload);
  }

  login(payload: { username: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/login`, payload);
  }

  getEvents(filters?: { q?: string; location?: string }): Observable<EventItem[]> {
    let params = new HttpParams();
    if (filters?.q) {
      params = params.set('q', filters.q);
    }
    if (filters?.location) {
      params = params.set('location', filters.location);
    }

    return this.http.get<EventItem[]>(`${this.baseUrl}/events`, { params });
  }

  createEvent(token: string, payload: {
    title: string;
    date: string;
    location: string;
    description: string;
    capacity: number;
  }): Observable<EventItem> {
    return this.http.post<EventItem>(`${this.baseUrl}/events`, payload, {
      headers: this.authHeaders(token)
    });
  }

  deleteEvent(token: string, eventId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/events/${eventId}`, {
      headers: this.authHeaders(token)
    });
  }

  createBooking(token: string, payload: { eventId: number; tickets: number }): Observable<unknown> {
    return this.http.post(`${this.baseUrl}/bookings`, payload, {
      headers: this.authHeaders(token)
    });
  }

  myBookings(token: string): Observable<BookingItem[]> {
    return this.http.get<BookingItem[]>(`${this.baseUrl}/bookings/my`, {
      headers: this.authHeaders(token)
    });
  }

  private authHeaders(token: string): HttpHeaders {
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }
}
