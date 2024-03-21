import { Inject, Injectable, InjectionToken } from '@angular/core';

export const CONFIGURATION: InjectionToken<Configuration> = new InjectionToken('Configuration');

export interface Configuration {
  apiUrl: string;
}
@Injectable({
  providedIn: 'root'
})

export class ConfigurationService {

  constructor(@Inject(CONFIGURATION) public readonly config: Configuration) {
  }

  get apiUrl(): string {
      return this.config.apiUrl;
  }
}
