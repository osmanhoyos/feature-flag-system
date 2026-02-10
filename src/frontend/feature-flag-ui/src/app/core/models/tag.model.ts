export interface Tag {
  id: string;
  name: string;
  color?: string;
  description?: string;
  createdAt?: Date;
  featureFlagCount?: number;
}

export interface CreateTagRequest {
  name: string;
  color?: string;
  description?: string;
}

export interface UpdateTagRequest {
  name?: string;
  color?: string;
  description?: string;
}
