import { Component, Inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { parse } from 'path';

@Component({
    selector: 'app-routine',
    templateUrl: './routine.component.html'
})
export class RoutineComponent {
    public classes: Class[];
    public class: Class = {
        classId: 0,
        className: ''
    };
    public routines: Routine[];
    public routine: Routine = {
        routineId: 0,
        classId: 0,
        weekDay: '',
        periodName: '',
        courseId: 0,
        teacherId: 0,
        className: '',
        courseName: '',
        teacherName: ''
    };
    public baseURL: string = 'http://localhost:63397/api';
    public HTTP: HttpClient = null;
    public isList: boolean = true;
    public isListRoutine: boolean = true;

    constructor(http: HttpClient) {
        this.HTTP = http;
        this.get();
        this.reset();
        this.getTeacher();
        this.getCourse();
    }

    get() {
        this.HTTP.get<Class[]>(this.baseURL + '/ClassRoutine/GetClass').subscribe(result => {
            this.classes = result;
        }, error => console.error(error));
    }

    reset() {
        this.routine.routineId = 0;
        this.routine.classId = 0;
        this.routine.weekDay = '';
        this.routine.periodName = '';
        this.routine.courseId = 0;
        this.routine.teacherId = 0;
        this.routine.className = '';
        this.routine.courseName = '';
        this.routine.teacherName = '';
    }

    goToList() {
        this.get();
        this.isList = true;
    }

    goToListRoutine() {
        this.isList = true;
        this.isListRoutine = true;
    }

    public className: string = '';
    public saturedayPeriods: Routine[] = [];
    public sundayPeriods: Routine[] = [];
    public mondayPeriods: Routine[] = [];
    public tuesdayPeriods: Routine[] = [];
    public wednesdayPeriods: Routine[] = [];
    public thursdayPeriods: Routine[] = [];
    getRoutine(item) {
        this.isList = false;
        this.isListRoutine = true;
        this.class = item;
        this.className = this.class.className !== '' ? this.class.className : ''
        this.HTTP.get<Routine[]>(this.baseURL + '/ClassRoutine/GetRoutineByClass?id=' + this.class.classId).subscribe(result => {
            this.routines = result;
            this.saturedayPeriods = this.routines.filter(x => x.weekDay === 'Saturday');
            this.sundayPeriods = this.routines.filter(x => x.weekDay === 'Sunday');
            this.mondayPeriods = this.routines.filter(x => x.weekDay === 'Monday');
            this.tuesdayPeriods = this.routines.filter(x => x.weekDay === 'Tuesday');
            this.wednesdayPeriods = this.routines.filter(x => x.weekDay === 'Wednesday');
            this.thursdayPeriods = this.routines.filter(x => x.weekDay === 'Thursday');
        }, error => console.error(error));
    }

    setRoutine(item) {
        this.routine = item;
        this.isListRoutine = false;
    }

    save() {
        var oRoutine = {
            classId: this.routine.classId,
            className: this.routine.className,
            courseId: parseInt(this.routine.courseId.toString()),
            courseName: this.routine.courseName,
            periodName: this.routine.periodName,
            routineId: this.routine.routineId,
            teacherId: parseInt(this.routine.teacherId.toString()),
            teacherName: this.routine.teacherName,
            weekDay: this.routine.weekDay,
        };
        this.HTTP.post(this.baseURL + '/ClassRoutine/SetRoutine', oRoutine).subscribe(result => {
            this.reset();
            this.isList = false;
            this.isListRoutine = true;
            this.getRoutine(result);
        }, error => console.error(error));
    }

    removeRoutine(item) {
        var isConfirm = confirm('Are you sure to delete?');
        if (isConfirm) {
            this.routine = item;
            this.HTTP.delete(this.baseURL + '/ClassRoutine?id=' + this.routine.routineId).subscribe(result => {
                this.reset();
                this.isList = false;
                this.isListRoutine = true;
                this.getRoutine(result);
            }, error => console.error(error));
        }
    }

    public listTeacher: any = [];
    getTeacher() {
        this.HTTP.get(this.baseURL + '/Teachers').subscribe(result => {
            this.listTeacher = result;
        }, error => console.error(error));
    }

    public listCourse: any = [];
    getCourse() {
        this.HTTP.get(this.baseURL + '/ClassRoutine/GetCourse').subscribe(result => {
            this.listCourse = result;
        }, error => console.error(error));
    }

}

interface Class {
    classId: number;
    className: string;
}

interface Routine {
    routineId: number,
    classId: number,
    weekDay: string,
    periodName: string,
    courseId: number,
    teacherId: number,
    className: string,
    courseName: string,
    teacherName: string
}
