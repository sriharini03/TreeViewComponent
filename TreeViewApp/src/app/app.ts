import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TreeViewComponent } from './tree-view/tree-view';

@Component({
  standalone: true,
  selector: 'app-root',
  imports: [RouterOutlet, TreeViewComponent],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App {
  protected readonly title = signal('TreeViewApp');
}
