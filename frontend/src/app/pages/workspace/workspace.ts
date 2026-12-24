
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

type Field = { key: string; label: string; type?: string; required?: boolean; options?: string[] };
type Row = Record<string, any> & { id: number };

@Component({
  selector: 'app-workspace',
  imports: [FormsModule],
  templateUrl: './workspace.html',
  styleUrl: './workspace.css'
})
export class Workspace {
  page = '';
  title = '';
  description = '';
  fields: Field[] = [];
  rows: Row[] = [];
  filtered: Row[] = [];
  query = '';
  filterValue = 'all';
  showForm = false;
  editingId: number | null = null;
  formData: Record<string, any> = {};
  readOnly = false;
  private storageKey = '';

  private configs: Record<string, {title:string;description:string;fields:Field[];seed:Row[];readOnly?:boolean}> = {
    staff: { title:'Staff Management', description:'Manage office users, planners and field technicians.', fields:[
      {key:'fullName',label:'Full name',required:true},{key:'email',label:'Email address',type:'email',required:true},
      {key:'role',label:'Role',type:'select',options:['admin','planner','field_staff'],required:true},
      {key:'isActive',label:'Status',type:'select',options:['Active','Inactive']}
    ], seed:[
      {id:1,fullName:'Admin User',email:'admin@homelab.test',role:'admin',isActive:'Active'},
      {id:2,fullName:'Planner One',email:'planner@homelab.test',role:'planner',isActive:'Active'},
      {id:3,fullName:'Ali Raza',email:'ali@homelab.test',role:'field_staff',isActive:'Active'},
      {id:4,fullName:'Sara Ahmed',email:'sara@homelab.test',role:'field_staff',isActive:'Inactive'}
    ]},
    patients: { title:'Patient Management', description:'Maintain patient contact information.', fields:[
      {key:'name',label:'Patient name',required:true},{key:'phone',label:'Phone number',required:true},{key:'email',label:'Email address',type:'email'}
    ], seed:[
      {id:1,name:'Ayesha Khan',phone:'0300-1234567',email:'ayesha@example.test'},
      {id:2,name:'Usman Tariq',phone:'0301-2345678',email:'usman@example.test'},
      {id:3,name:'Hina Malik',phone:'0302-3456789',email:'hina@example.test'}
    ]},
    sites: { title:'Patient Sites', description:'Manage registered home-visit addresses and contact details.', fields:[
      {key:'customerId',label:'Patient ID',type:'number',required:true},{key:'address',label:'Home address',required:true},
      {key:'contactName',label:'Site contact name'},{key:'contactPhone',label:'Site contact phone'},
      {key:'latitude',label:'Latitude',type:'number'},{key:'longitude',label:'Longitude',type:'number'}
    ], seed:[
      {id:1,customerId:1,address:'Johar Town, Lahore',contactName:'Ayesha Khan',contactPhone:'0300-1234567',latitude:31.4697,longitude:74.2728},
      {id:2,customerId:2,address:'Wapda Town, Lahore',contactName:'Usman Tariq',contactPhone:'0301-2345678',latitude:31.4372,longitude:74.2632}
    ]},
    jobs: { title:'Jobs & Visits', description:'Create visits, manage priorities and assign field staff.', fields:[
      {key:'title',label:'Visit title',required:true},{key:'description',label:'Description'},
      {key:'siteId',label:'Site ID',type:'number',required:true},{key:'date',label:'Visit date',type:'date',required:true},
      {key:'windowStart',label:'Window start',type:'time',required:true},{key:'windowEnd',label:'Window end',type:'time',required:true},
      {key:'priority',label:'Priority',type:'select',options:['low','normal','high']},
      {key:'assignedToName',label:'Assigned staff'},{key:'status',label:'Status',type:'select',options:['created','assigned','started','completed','failed']}
    ], seed:[
      {id:1,title:'Blood sample collection',description:'Routine sample collection',siteId:1,date:new Date().toISOString().slice(0,10),windowStart:'09:00',windowEnd:'10:00',priority:'normal',assignedToName:'Ali Raza',status:'assigned'},
      {id:2,title:'Home sample visit',description:'Scheduled collection',siteId:2,date:new Date().toISOString().slice(0,10),windowStart:'10:30',windowEnd:'11:30',priority:'high',assignedToName:'Sara Ahmed',status:'completed'},
      {id:3,title:'Follow-up collection',description:'Routine visit',siteId:1,date:new Date().toISOString().slice(0,10),windowStart:'12:00',windowEnd:'13:00',priority:'low',assignedToName:'Unassigned',status:'created'}
    ]},
    schedule: { title:'Visit Schedule', description:'Review planned visits by date and assigned staff.', fields:[], seed:[], readOnly:true },
    history: { title:'Job History', description:'Review recorded job status changes.', fields:[], seed:[
      {id:1,jobId:2,oldStatus:'assigned',newStatus:'completed',changedBy:'Sara Ahmed',changedAt:'Today, 11:25 AM',note:'Visit completed'},
      {id:2,jobId:1,oldStatus:'created',newStatus:'assigned',changedBy:'Planner One',changedAt:'Today, 08:15 AM',note:'Assigned to Ali Raza'}
    ], readOnly:true }
  };

  constructor(route: ActivatedRoute) {
    route.data.subscribe(data => this.loadPage(data['page'] ?? 'staff'));
  }

  private loadPage(page: string): void {
    this.page = page;
    const config = this.configs[this.page];
    this.title = config.title; this.description = config.description;
    this.fields = config.fields; this.readOnly = !!config.readOnly;
    this.storageKey = 'homelab-demo-' + this.page;
    const saved = localStorage.getItem(this.storageKey);
    if (this.page === 'schedule') {
      const jobs = JSON.parse(localStorage.getItem('homelab-demo-jobs') ?? 'null');
      this.rows = jobs ?? this.configs['jobs'].seed.map(row => ({...row}));
    } else {
      this.rows = saved ? JSON.parse(saved) : config.seed.map(row => ({...row}));
    }
    this.query = '';
    this.filterValue = 'all';
    this.showForm = false;
    this.applyFilter();
  }

  get columns(): string[] {
    if (this.page === 'history') return ['jobId','oldStatus','newStatus','changedBy','changedAt','note'];
    if (this.page === 'schedule') return ['title','date','windowStart','windowEnd','assignedToName','status'];
    return this.fields.map(field => field.key);
  }

  label(key: string): string {
    const field = this.fields.find(item => item.key === key);
    const labels: Record<string,string> = {jobId:'Job ID',oldStatus:'Previous status',newStatus:'New status',changedBy:'Changed by',changedAt:'Changed at',note:'Note',title:'Visit title',date:'Date',windowStart:'Start',windowEnd:'End',assignedToName:'Assigned staff',status:'Status',customerId:'Patient ID',siteId:'Site ID',fullName:'Full name',isActive:'Status'};
    return field?.label ?? labels[key] ?? key;
  }

  applyFilter(): void {
    const q = this.query.trim().toLowerCase();
    this.filtered = this.rows.filter(row => {
      const matches = !q || Object.values(row).some(value => String(value).toLowerCase().includes(q));
      const status = this.page === 'staff' ? row['isActive'] : row['status'];
      return matches && (this.filterValue === 'all' || String(status).toLowerCase() === this.filterValue.toLowerCase());
    });
    if (this.page === 'schedule') this.filtered = this.filtered.filter(row => row['date'] === new Date().toISOString().slice(0,10));
  }

  openAdd(): void {
    this.editingId = null; this.formData = {};
    for (const field of this.fields) {
      if (field.key === 'date') this.formData[field.key] = new Date().toISOString().slice(0,10);
      else if (field.key === 'priority') this.formData[field.key] = 'normal';
      else if (field.key === 'status') this.formData[field.key] = 'created';
      else if (field.key === 'isActive') this.formData[field.key] = 'Active';
      else this.formData[field.key] = '';
    }
    this.showForm = true;
  }

  openEdit(row: Row): void { this.editingId = row.id; this.formData = {...row}; this.showForm = true; }

  save(): void {
    const data = {...this.formData};
    for (const field of this.fields) if (field.type === 'number' && data[field.key] !== '') data[field.key] = Number(data[field.key]);
    if (this.editingId !== null) this.rows = this.rows.map(row => row.id === this.editingId ? {...row,...data} : row);
    else this.rows = [...this.rows,{id:Date.now(),...data}];
    this.persist(); this.showForm = false; this.applyFilter();
  }

  remove(row: Row): void {
    if (!confirm('Delete this record?')) return;
    this.rows = this.rows.filter(item => item.id !== row.id); this.persist(); this.applyFilter();
  }

  toggleActive(row: Row): void {
    row['isActive'] = row['isActive'] === 'Active' ? 'Inactive' : 'Active';
    this.persist(); this.applyFilter();
  }

  private persist(): void { localStorage.setItem(this.storageKey, JSON.stringify(this.rows)); }
}
