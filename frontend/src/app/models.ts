export interface AuthResponse {
  token: string;
  username: string;
  role: string;
}

export interface EventItem {
  eventId: number;
  title: string;
  date: string;
  location: string;
  description: string;
  capacity: number;
}

export interface BookingItem {
  bookingId: number;
  tickets: number;
  bookedAtUtc: string;
  event: {
    eventId: number;
    title: string;
    date: string;
    location: string;
  };
}
