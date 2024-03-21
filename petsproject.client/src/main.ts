import { MissingTranslationStrategy, enableProdMode } from '@angular/core';
import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';

import { AppModule } from './app/app.module';
import { environment } from './environments/environment';
import { CONFIGURATION, Configuration } from './app/services/configuration.service';

if (environment.production) {
  enableProdMode();
}

bootstrapApp();


async function bootstrapApp(): Promise<void> {
  const config = await loadConfig();

  const providers = [
      { provide: CONFIGURATION, useValue: config }
  ];

  platformBrowserDynamic(providers)
      .bootstrapModule(AppModule, { providers, missingTranslation: MissingTranslationStrategy.Warning })
      .catch(err => console.error(err));

}

async function loadConfig(): Promise<Configuration | null> {
  try {
      const response = await fetch('assets/config.json');
      return response.ok ? await response.json() : null;
  } catch {
      return null;
  }
}