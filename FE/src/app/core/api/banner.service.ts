import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BannerService {
  public apiUrl = environment.API_URL;

  constructor(private http: HttpClient) {}

  createBanner(body: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/api/banner/create-banner`, body);
  }

  updateBanner(body: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/api/banner/update-banner`, body);
  }

  getAllBanners(): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/banner/get-all-banners`);
  }

  getBannersByOwner(pageNumber: number = 1, pageSize: number = 10, title?: string): Observable<any> {
    let params: any = {
      pageNumber,
      pageSize
    };
  
    if (title && title.trim() !== '') {
      params.title = title.trim();
    }
  
    return this.http.get(`${this.apiUrl}/api/banner/get-banners-by-owner`, { params });
  }

  getBannerById(id: string): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/banner/get-banner-by-id/${id}`);
  }

  deleteBanner(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/api/banner/delete-banner/${id}`);
  }
}