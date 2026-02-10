export interface FeatureFlag {
  id?: string;
  name: string;
  key: string;
  description: string;
  type: FeatureFlagType;
  isEnabled: boolean;
  createdAt?: Date;
  updatedAt?: Date;
  tags: FlagTag[];
  environments: FeatureFlagEnvironment[];
  rolloutPercentage?: number;
  segmentationRules?: SegmentationRule[];
}

export enum FeatureFlagType {
  Boolean = 'Boolean'
}

export interface FeatureFlagEnvironment {
  environmentId: string;
  environmentName: string;
  isEnabled: boolean;
  rolloutPercentage: number;
  value?: any;
  updatedAt?: Date;
}

export interface SegmentationRule {
  id?: string;
  name: string;
  conditions: FlagSegmentCondition[];
  percentage: number;
}

export interface FlagSegmentCondition {
  attribute: string;
  operator: FlagConditionOperator;
  value: any;
}

export enum FlagConditionOperator {
  Equals = 'Equals',
  NotEquals = 'NotEquals',
  Contains = 'Contains',
  GreaterThan = 'GreaterThan',
  LessThan = 'LessThan',
  In = 'In'
}

export interface FlagTag {
  id?: string;
  name: string;
  color?: string;
}

export interface CreateFeatureFlagRequest {
  name: string;
  key: string;
  description: string;
  type: FeatureFlagType;
  tagIds?: string[];
}

export interface UpdateFeatureFlagRequest {
  name?: string;
  description?: string;
  type?: FeatureFlagType;
  tagIds?: string[];
}

export interface ToggleFeatureFlagRequest {
  isEnabled: boolean;
  environmentId?: string;
}
