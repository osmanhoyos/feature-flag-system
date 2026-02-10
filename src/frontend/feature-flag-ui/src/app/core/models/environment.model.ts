export interface Environment {
  id: string;
  name: string;
  key: string;
  description?: string;
  isProduction: boolean;
  createdAt?: Date;
  updatedAt?: Date;
}

export interface CreateEnvironmentRequest {
  name: string;
  key: string;
  description?: string;
  isProduction: boolean;
}
