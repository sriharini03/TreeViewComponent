import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TreeNode } from '../models/tree-node.model';
 
@Injectable({
  providedIn: 'root'
})
export class TreeService {
 
  private apiUrl = 'http://localhost:5010/api/tree';
 
  constructor(private http: HttpClient) {}
 
  getAllNodes(): Observable<any> {
    return this.http.get(`${this.apiUrl}/nodes`);
  }
 
  getNodeById(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/nodes/${id}`);
  }
 
  addNode(node: TreeNode): Observable<any> {
    return this.http.post(`${this.apiUrl}/nodes`, node);
  }
 
  updateNode(node: TreeNode): Observable<any> {
    return this.http.put(`${this.apiUrl}/nodes/${node.id}`, node);
  }
 
  deleteNode(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/nodes/${id}`);
  }

 
}
 