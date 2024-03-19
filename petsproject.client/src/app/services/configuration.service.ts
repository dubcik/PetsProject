import { Inject, Injectable, InjectionToken } from '@angular/core';

export const CONFIGURATION: InjectionToken<Configuration> = new InjectionToken('Configuration');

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
export interface Configuration {
  apiUrl: string;
}
export const APP_CONFIG: Configuration = {
  apiUrl: 'https://localhost:64865' // Replace with your actual API URL
};