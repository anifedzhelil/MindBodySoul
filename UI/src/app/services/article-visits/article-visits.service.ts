import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ArticleVisitsService {
  constructor(private http: HttpClient) {}


  registerVisit(articleId: string): Observable<void> {
    return this.http.post<void>(
      `${environment.apiBaseUrl}/api/articlevisits/register/${articleId}?addAuth=true`, null
    );
  }
}
