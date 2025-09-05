import { Component } from '@angular/core';
import { HeaderComponent } from "./header/header.component";
import { ServerStatusComponent } from "./Dashboard/server-status/server-status.component";
import { TrafficComponent } from "./Dashboard/traffic/traffic.component";
import { TicketsComponent } from "./Dashboard/tickets/tickets.component";
import { DashboardItemComponent } from "./Dashboard/dashboard-item/dashboard-item.component";

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html',
  imports: [HeaderComponent, ServerStatusComponent, TrafficComponent, TicketsComponent, DashboardItemComponent],
})
export class AppComponent {
   currentStatus = 'online';
}
