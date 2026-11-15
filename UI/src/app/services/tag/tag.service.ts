import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Tag } from 'src/app/models/tag/tag.model';
import { TagsWithArticleCount } from 'src/app/models/tag/tags-with-article-count';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class TagService {
  constructor(private http: HttpClient) {}

  getAllTags(): Observable<Tag[]> {
    return this.http.get<Tag[]>(`${environment.apiBaseUrl}/api/Tags`);
  }

  getTagsWithArticleCount(): Observable<TagsWithArticleCount[]> {
    return this.http.get<TagsWithArticleCount[]>(`${environment.apiBaseUrl}/api/Tags/with-count`);
  }

  addTag(model: Tag): Observable<void>{
    return this.http.post<void>(
      `${environment.apiBaseUrl}/api/tags?addAuth=true`, model
    );
  }

  getTagById(id: string): Observable<Tag> {
    return this.http.get<Tag>(
      `${environment.apiBaseUrl}/api/tags/${id}`
    );
  }

  updateTag(id: string, model: Tag): Observable<void>{
    return this.http.put<void>(
      `${environment.apiBaseUrl}/api/tags/${id}?addAuth=true`,  model
    )
  }

  deleteTag(id: string): Observable<void>{
    return this.http.delete<void>(
      `${environment.apiBaseUrl}/api/tags/${id}?addAuth=true`
    );
  }
}
