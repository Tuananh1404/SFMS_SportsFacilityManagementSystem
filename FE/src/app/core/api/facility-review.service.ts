import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FacilityReviewService {
  public apiUrl = environment.API_URL;

  constructor(private http: HttpClient) {}

  getFacilityReviews(facilityId: string, pageNumber: number = 1, pageSize: number = 10): Observable<any> {
    let params = new HttpParams()
      .set('facilityId', facilityId)
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);
    return this.http.get(this.apiUrl + `/api/facilityreview/get-reviews-by-facility`, { params });
  }

  checkReviewed(userId: string, bookingId: string): Observable<any> {
    let params = new HttpParams()
      .set('userId', userId)
      .set('bookingId', bookingId);
  
    return this.http.get(`${this.apiUrl}/api/facilityreview/check-reviewed`, { params });
  }
  
  

  submitReview(body: any): Observable<any> {
    return this.http.post(this.apiUrl + `/api/facilityreview/create`, body);
  }

  updateReview(body: any): Observable<any> {
    return this.http.put(this.apiUrl + `/api/facilityreview/update`, body);
  }
  

  removeReview(id: string): Observable<any> {
    const params = new HttpParams().set('id', id);
    return this.http.delete(`${this.apiUrl}/api/facilityreview/delete`, { params });
  }
  getReviewsByOwner(pageNumber: number = 1, pageSize: number = 10): Observable<any> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);
    return this.http.get(this.apiUrl + `/api/FacilityReview/by-owner`, { params });
  }
  
}
