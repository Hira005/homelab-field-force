import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface StaffMember {
  id: number;
  name: string;
  email: string;
  role: string;
  active: boolean;
}

@Component({
  selector: 'app-staff',
  imports: [FormsModule],
  templateUrl: './staff.html',
  styleUrl: './staff.css',
})
export class Staff {
  showForm = false;

  staffMembers: StaffMember[] = [
    {
      id: 1,
      name: 'Admin User',
      email: 'admin@homelab.test',
      role: 'Admin',
      active: true
    },
    {
      id: 2,
      name: 'Planner One',
      email: 'planner@homelab.test',
      role: 'Planner',
      active: true
    },
    {
      id: 3,
      name: 'Technician Ali',
      email: 'ali@homelab.test',
      role: 'Field Staff',
      active: true
    },
    {
      id: 4,
      name: 'Technician Sara',
      email: 'sara@homelab.test',
      role: 'Field Staff',
      active: false
    }
  ];

  newStaff = {
    name: '',
    email: '',
    role: 'Planner'
  };

  get activeCount(): number {
    return this.staffMembers.filter(member => member.active).length;
  }

  get technicianCount(): number {
    return this.staffMembers.filter(
      member => member.role === 'Field Staff'
    ).length;
  }

  addStaff(event: Event): void {
    event.preventDefault();

    this.staffMembers.push({
      id: Date.now(),
      name: this.newStaff.name,
      email: this.newStaff.email,
      role: this.newStaff.role,
      active: true
    });

    this.newStaff = {
      name: '',
      email: '',
      role: 'Planner'
    };

    this.showForm = false;
  }

  toggleStatus(id: number): void {
    const member = this.staffMembers.find(item => item.id === id);

    if (member) {
      member.active = !member.active;
    }
  }
}