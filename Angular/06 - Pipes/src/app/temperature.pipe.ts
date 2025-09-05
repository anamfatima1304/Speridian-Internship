import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
    name: 'temp',
    standalone: true
})
export class TemperaturePipe implements PipeTransform{

    // executed automatically by angular
    transform(value: string | number | null, inputType: 'cel' | 'fah', outputType? : 'cel' | 'fah') {
        if(!value){
            return value;
        }
        
        let val : number;

        if (typeof value === 'string') {
            val = parseFloat(value);
        }
        else{
            val = value;
        }

        let outputTemp = val;;
        if (inputType === 'cel' && outputType === 'fah'){
        const outputTemp = val * (9/5) + 32;
        }
        else if (inputType === 'fah' && outputType === 'cel'){
        const outputTemp = (val - 32) * (5/9);
        }

        let Symbol : '°F' | '°C';

        if(!outputTemp){
            Symbol = inputType === 'cel' ? '°C' : '°F';
        }
        else{
            Symbol = outputType === 'cel' ? '°C' : '°F';
        }
        return `${outputTemp.toFixed(2)} ${Symbol}`;
    }
}