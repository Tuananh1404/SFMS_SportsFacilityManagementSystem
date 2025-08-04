import { FacilityService } from './../../core/api/facility.service';
import { CommonModule } from '@angular/common';
import { Component, OnInit, AfterViewInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import * as L from 'leaflet';
import { FormsModule } from '@angular/forms'; 

@Component({
  selector: 'app-info-contact',
  templateUrl: './info-contact.component.html',
  imports: [CommonModule, FormsModule],
  styleUrls: ['./info-contact.component.scss'],
  standalone: true
})
export class InfoContactComponent implements OnInit, AfterViewInit {
  facility: any;
  private map!: L.Map;
  listContact: any[] = [];
  searchName = '';
  searchAddress = '';
  searchType = '';


  constructor(
    private route: ActivatedRoute,
    private facilityService: FacilityService
  ) {}

  ngOnInit(): void {
    this.facilityService.getAllFacility(1, 100).subscribe({
      next: (res) => {
        this.listContact = res.data;
        this.listContact.forEach(facility => this.geocodeAndAddMarker(facility));
      },
      error: (err) => console.error('Lỗi khi lấy danh sách sân:', err)
    });
  }

  ngAfterViewInit(): void {
    // ✅ Gán lại icon mặc định để tránh lỗi 404
    delete (L.Icon.Default.prototype as any)._getIconUrl;
  
    L.Icon.Default.mergeOptions({
      iconRetinaUrl: 'assets/leaflet/marker-icon-2x.png',
      iconUrl: 'assets/leaflet/marker-icon.png',
      shadowUrl: 'assets/leaflet/marker-shadow.png'
    });
  
    // ✅ Khởi tạo map
    this.map = L.map('map', {
      center: [21.01, 105.53],
      zoom: 13,
      zoomControl: true,
    });
  
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors'
    }).addTo(this.map);
  }
  
  

  geocodeAndAddMarker(item: any): void {
    const query = encodeURIComponent(item.address);
    fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${query}`)
      .then(res => res.json())
      .then(data => {
        console.log('👉 Geocode result for:', item.name, data);
        if (data.length > 0) {
          const lat = parseFloat(data[0].lat);
          const lng = parseFloat(data[0].lon);
  
          const markerOptions: any = {};
          if ((L as any).AwesomeMarkers?.icon) {
            markerOptions.icon = (L as any).AwesomeMarkers.icon({
              icon: 'fa-futbol',
              prefix: 'fa',
              markerColor: 'red'
            });
          }
  
          L.marker([lat, lng], markerOptions)
            .addTo(this.map)
            .bindPopup(`<b>${item.name}</b><br>${item.address}`);
        } else {
          console.warn('Không tìm thấy địa chỉ:', item.address);
        }
      })
      .catch(err => console.error('Lỗi gọi Nominatim:', err));
  }
  
  

  goToLocation(item: any): void {
    const query = encodeURIComponent(item.address);
    fetch(`https://nominatim.openstreetmap.org/search?format=json&q=${query}`)
      .then(res => res.json())
      .then(data => {
        if (data.length > 0) {
          const lat = parseFloat(data[0].lat);
          const lng = parseFloat(data[0].lon);
  
          this.map.flyTo([lat, lng], 16);
  
          const markerOptions: any = {};
          if ((L as any).AwesomeMarkers?.icon) {
            markerOptions.icon = (L as any).AwesomeMarkers.icon({
              icon: 'fa-futbol',
              prefix: 'fa',
              markerColor: 'red'
            });
          }
  
          L.marker([lat, lng], markerOptions)
            .addTo(this.map)
            .bindPopup(`<b>${item.name}</b><br>${item.address}`)
            .openPopup();
        } else {
          console.warn('Không tìm thấy vị trí cho:', item.address);
        }
      })
      .catch(err => {
        console.error('Lỗi khi gọi Nominatim:', err);
      });
  }
  filterContact(): void {
    const name = this.searchName?.trim().toLowerCase() || '';
    const address = this.searchAddress?.trim().toLowerCase() || '';
    const type = this.searchType?.trim().toLowerCase() || '';
  
    const filtered = this.listContact.filter(item =>
      (!name || item.name.toLowerCase().includes(name)) &&
      (!address || item.address.toLowerCase().includes(address)) &&
      (!type || item.type.toLowerCase().includes(type))
    );
  
    // Xoá toàn bộ marker cũ
    this.map.eachLayer((layer: any) => {
      if (layer instanceof L.Marker && !(layer as any)._isBaseLayer) {
        this.map.removeLayer(layer);
      }
    });
  
    // Thêm lại các marker phù hợp
    filtered.forEach(item => this.geocodeAndAddMarker(item));
  }
  
  
}
