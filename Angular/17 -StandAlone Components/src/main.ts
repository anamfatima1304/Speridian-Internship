import { enableProdMode, importProvidersFrom } from '@angular/core';
import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';
import { environment } from './environments/environment';
import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { AnalyticsService } from './app/shared/analytics.service';

if (environment.production) {
  enableProdMode();
}

bootstrapApplication(AppComponent
  // , { providers: [AnalyticsService] }
  // importProvidersFrom(AppRoutingModule)
);
// platformBrowserDynamic().bootstrapModule(AppModule)
//   .catch(err => console.error(err));


// Loading Standalone components lazily
// loadcomponent: () => import('./about/about.componrnt').them(mod=>modAboutComponent)