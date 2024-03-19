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