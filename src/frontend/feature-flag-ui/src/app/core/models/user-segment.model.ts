export interface UserSegment {
  id: string;
  name: string;
  description?: string;
  conditions: SegmentCondition[];
  createdAt?: Date;
  updatedAt?: Date;
}

export interface SegmentCondition {
  id?: string;
  attribute: string;
  operator: ConditionOperator;
  value: any;
}

export enum ConditionOperator {
  Equals = 'Equals',
  NotEquals = 'NotEquals',
  Contains = 'Contains',
  NotContains = 'NotContains',
  GreaterThan = 'GreaterThan',
  LessThan = 'LessThan',
  GreaterThanOrEqual = 'GreaterThanOrEqual',
  LessThanOrEqual = 'LessThanOrEqual',
  In = 'In',
  NotIn = 'NotIn',
  StartsWith = 'StartsWith',
  EndsWith = 'EndsWith'
}
