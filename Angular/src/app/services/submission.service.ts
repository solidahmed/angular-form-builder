import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FormSubmission } from '../models/form.model';
import { environment } from '../../environments/environment';

export interface SubmissionFilters {
  formId?: string;
  status?: string;
  submissionType?: string;
  companyName?: string;
  page?: number;
  pageSize?: number;
}

export interface StatusUpdate {
  status: string;
  approvalType?: string;
  activityEntry?: {
    action: string;
    comments: string;
    reviewedBy: string;
    metadata?: Record<string, unknown>;
  };
}

@Injectable({
  providedIn: 'root'
})
export class SubmissionService {
  private readonly apiUrl = `${environment.apiUrl}/submissions`;

  constructor(private http: HttpClient) {}

  getSubmissions(filters?: SubmissionFilters): Observable<FormSubmission[]> {
    let params = new HttpParams();
    if (filters) {
      if (filters.formId) params = params.set('formId', filters.formId);
      if (filters.status) params = params.set('status', filters.status);
      if (filters.submissionType) params = params.set('submissionType', filters.submissionType);
      if (filters.companyName) params = params.set('companyName', filters.companyName);
      if (filters.page !== undefined) params = params.set('page', filters.page.toString());
      if (filters.pageSize !== undefined) params = params.set('pageSize', filters.pageSize.toString());
    }
    return this.http.get<FormSubmission[]>(this.apiUrl, { params });
  }

  getSubmission(id: string): Observable<FormSubmission> {
    return this.http.get<FormSubmission>(`${this.apiUrl}/${id}`);
  }

  createSubmission(submission: Partial<FormSubmission>): Observable<FormSubmission> {
    return this.http.post<FormSubmission>(this.apiUrl, submission);
  }

  updateSubmission(id: string, updates: Partial<FormSubmission>): Observable<FormSubmission> {
    return this.http.put<FormSubmission>(`${this.apiUrl}/${id}`, updates);
  }

  updateStatus(id: string, update: StatusUpdate): Observable<FormSubmission> {
    return this.http.patch<FormSubmission>(`${this.apiUrl}/${id}/status`, update);
  }

  deleteSubmission(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
