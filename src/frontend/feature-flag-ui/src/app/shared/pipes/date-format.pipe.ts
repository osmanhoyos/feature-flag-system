import { Pipe, PipeTransform } from '@angular/core';
import { format, formatDistanceToNow } from 'date-fns';

@Pipe({
  name: 'dateFormat'
})
export class DateFormatPipe implements PipeTransform {
  transform(value: Date | string | null | undefined, formatStr: string = 'PPpp'): string {
    if (!value) return '';

    const date = typeof value === 'string' ? new Date(value) : value;

    if (formatStr === 'relative') {
      return formatDistanceToNow(date, { addSuffix: true });
    }

    return format(date, formatStr);
  }
}
