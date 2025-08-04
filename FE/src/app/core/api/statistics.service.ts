import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class StatisticsService {
  public apiUrl = environment.API_URL;

  constructor(private http: HttpClient) {}

  // ✅ Doanh thu tháng hiện tại (có truyền month & year)
  getMonthlyRevenue(month: number, year: number): Observable<any> {
    const params = new HttpParams()
      .set('month', month.toString())
      .set('year', year.toString());

    return this.http.get(`${this.apiUrl}/api/owner/statistics/monthly-revenue`, { params });
  }

  // ✅ Số đơn trong tháng (có truyền month & year)
  getMonthlyBookingCount(month: number, year: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/owner/statistics/monthly-booking-count`, {
      params: {
        month: month.toString(),
        year: year.toString()
      }
    });
  }
  

  // ✅ API biểu đồ số đơn theo sân (theo tháng)
  getMonthlyBookingChart(): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/owner/statistics/chart-bookings-month`);
  }
  

  // ✅ Tổng số đơn hôm nay
  getTodayBookings(): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/owner/statistics/total-bookings-today`);
  }

  // ✅ Tổng số sự kiện của owner
  getTotalEvents(): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/owner/statistics/total-events`);
  }

  // ✅ Tổng số sân của owner
  getTotalFacilities(): Observable<any> {
    return this.http.get(`${this.apiUrl}/api/owner/statistics/total-facilities`);
  }


  getMonthlyRevenueDetail(
    facilityId?: string,
    fromDate?: string,
    toDate?: string,
    slotId?: string,
    status?: number // ✅ đúng kiểu number
  ): Observable<any> {
    let params = new HttpParams();
    if (facilityId) params = params.set('facilityId', facilityId);
    if (fromDate) params = params.set('fromDate', fromDate);
    if (toDate) params = params.set('toDate', toDate);
    if (slotId) params = params.set('slotId', slotId);
    if (status !== undefined && status !== null) {
      params = params.set('status', status.toString());
    }
    return this.http.get(`${this.apiUrl}/api/owner/statistics/monthly-revenue-detail`, { params });
  }
  
  
      getOwnerBookings(filter: {
        facilityId?: string;
        fromDate?: string;
        toDate?: string;
        status?: number;
        customerName?: string;
        bookingCode?: string;
        customerPhone?: string;
        slotId?: string; 
      }): Observable<any> {
        let params = new HttpParams();
      
        if (filter.facilityId) params = params.set('facilityId', filter.facilityId);
        if (filter.fromDate) params = params.set('fromDate', filter.fromDate);
        if (filter.toDate) params = params.set('toDate', filter.toDate);
        if (filter.status !== undefined && filter.status !== null) {
          params = params.set('status', filter.status.toString());
        }
        if (filter.customerName) params = params.set('customerName', filter.customerName);
        if (filter.customerPhone) params = params.set('customerPhone', filter.customerPhone);
        if (filter.bookingCode) params = params.set('bookingCode', filter.bookingCode);
        if (filter.slotId) params = params.set('slotId', filter.slotId); 
      
        return this.http.get(`${this.apiUrl}/api/owner/statistics/owner-bookings`, { params });
      }
      

}
