
import { Component } from '@angular/core';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-technician',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './technician.html',
  styleUrl: './technician.css'
})
export class Technician {
  technicianName = 'Technician';
  today = new Date();

  jobs = [
    {
      id: 1,
      title: 'Blood Sample Collection',
      patient: 'Patient A',
      address: 'Johar Town, Lahore',
      time: '09:00 AM',
      priority: 'High',
      status: 'Assigned'
    },
    {
      id: 2,
      title: 'Sample Pickup',
      patient: 'Patient B',
      address: 'Model Town, Lahore',
      time: '11:30 AM',
      priority: 'Normal',
      status: 'Assigned'
    },
    {
      id: 3,
      title: 'Lab Report Delivery',
      patient: 'Patient C',
      address: 'Garden Town, Lahore',
      time: '02:00 PM',
      priority: 'Low',
      status: 'Assigned'
    }
  ];
}
