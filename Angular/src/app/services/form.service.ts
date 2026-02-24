import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Form, FormField, FormTemplate } from '../models/form.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class FormService {
  private readonly apiUrl = `${environment.apiUrl}/forms`;

  constructor(private http: HttpClient) {}

  // ── Forms ───────────────────────────────────────────────────────

  getForms(): Observable<Form[]> {
    return this.http.get<Form[]>(this.apiUrl);
  }

  getForm(id: string): Observable<Form> {
    return this.http.get<Form>(`${this.apiUrl}/${id}`);
  }

  saveForm(form: Partial<Form> & { id?: string }): Observable<Form> {
    if (form.id) {
      return this.http.put<Form>(`${this.apiUrl}/${form.id}`, form);
    }
    return this.http.post<Form>(this.apiUrl, form);
  }

  publishForm(form: Form): Observable<Form> {
    return this.http.post<Form>(`${this.apiUrl}/${form.id}/publish`, {});
  }

  moveToDraft(form: Form): Observable<Form> {
    return this.http.post<Form>(`${this.apiUrl}/${form.id}/draft`, {});
  }

  deleteForm(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  // ── Fields ──────────────────────────────────────────────────────

  getFields(formId: string): Observable<FormField[]> {
    return this.http.get<FormField[]>(`${this.apiUrl}/${formId}/fields`);
  }

  addField(formId: string, field: Partial<FormField>): Observable<FormField> {
    return this.http.post<FormField>(`${this.apiUrl}/${formId}/fields`, field);
  }

  updateField(formId: string, fieldId: string, updates: Partial<FormField>): Observable<FormField> {
    return this.http.put<FormField>(`${this.apiUrl}/${formId}/fields/${fieldId}`, updates);
  }

  deleteField(formId: string, fieldId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${formId}/fields/${fieldId}`);
  }

  reorderFields(formId: string, orderedFieldIds: string[]): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${formId}/fields/reorder`, orderedFieldIds);
  }

  // ── Templates ───────────────────────────────────────────────────

  getTemplates(): Observable<FormTemplate[]> {
    return this.http.get<FormTemplate[]>(`${this.apiUrl}/templates`);
  }

  getTemplate(id: string): Observable<FormTemplate> {
    return this.http.get<FormTemplate>(`${this.apiUrl}/templates/${id}`);
  }
}
