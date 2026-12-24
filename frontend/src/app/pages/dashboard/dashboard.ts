import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard {
  today = new Date().toLocaleDateString('en', { weekday: 'long', month: 'long', day: 'numeric' });
  metrics = [
    { label: 'Total Patients', value: '120', note: 'Registered customers', icon: '♡' },
    { label: 'Active Staff', value: '18', note: 'Office and field team', icon: '♙' },
    { label: "Today's Visits", value: '24', note: 'Scheduled home visits', icon: '▤' },
    { label: 'Unassigned Visits', value: '7', note: 'Require staff assignment', icon: '◷' }
  ];
  visits = [
    { patient: 'Ayesha Khan', address: 'Johar Town, Lahore', time: '09:00 – 10:00', staff: 'Ali Raza', status: 'assigned' },
    { patient: 'Usman Tariq', address: 'Wapda Town, Lahore', time: '10:30 – 11:30', staff: 'Sara Ahmed', status: 'completed' },
    { patient: 'Hina Malik', address: 'Model Town, Lahore', time: '12:00 – 13:00', staff: 'Unassigned', status: 'created' }
  ];
}
