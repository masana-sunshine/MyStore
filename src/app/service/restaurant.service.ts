import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { restaurant } from "../shared/restaurant";
import { user } from '../shared/useraccount';

@Injectable({
    providedIn: 'root'
})
export class restaurantService {

    constructor() {
        if (!localStorage.getItem('restaurant')) {
            let restaurants = [
                {
                    "id": 1,
                    "name": "Wimpy",
                    "rating": 4.7,
                    "address": "1122 Burnett St, Hatfield, Pretoria, 0083",
                    "distance": "1.8 km",
                    //Dish details
                    "dishType": "South African",
                    "dishName": "Cheese Burger & chips",
                    "prepTime": " 30 min",
                    "Price": 65.90,
                    "image": "assets/wimpy/logo.png",
                    "DeliveryFee": 15
                },
                {
                    "id": 2,
                    "name": "Steers",
                    "rating": 4.3,
                    "address": "1303 Pretorius St, Hatfield, Pretoria, 0083",
                    "distance": "2.2 km",
                    //Dish details
                    "dishType": "Fast Food",
                    "dishName": "Mighty King Steer burger",
                    "prepTime": " 55 min",
                    "Price": 106.90,
                    "image": "assets/steers/burger king steer.jpg",
                    "DeliveryFee": 15
                },
                {
                    "id": 3,
                    "name": "Debonairs Pizza",
                    "rating": 4.5,
                    "address": "1303 Pretorius St, Hatfield, Pretoria, 0083",
                    "distance": "2.5 km",
                    //Dish details
                    "dishType": "South African",
                    "dishName": "Meaty triple decker pizza",
                    "prepTime": " 60 min",
                    "Price": 189.90,
                    "image": "assets/debonairs/meaty-triple-decker.webp",
                    "DeliveryFee": 20
                },
                {
                    "id": 4,
                    "name": "Mc Donalds",
                    "rating": 4.2,
                    "address": "1115 Burnett St, Hatfield, Pretoria, 0028",
                    "distance": "2.1 km",
                    //Dish details
                    "dishType": "American",
                    "dishName": "Big Mac Beef Meal",
                    "prepTime": " 45 min",
                    "Price": 91.90,
                    "image": "assets/mcdonalds/bigmacmeal.jpg",
                    "DeliveryFee": 20
                },

            ]
            localStorage.setItem('restaurants', JSON.stringify(restaurants))
        }

        if (!localStorage.getItem('user')) {
            let myUser = [
                {
                    "id": 1,
                    "name": "Mila Mbopha",
                    "address": "University of Pretoria, Lynnwood Rd, Hatfield",
                    "phonenumber": 635366403
                }
            ]
            localStorage.setItem('user', JSON.stringify(myUser))
        }
    }

    getRestaurant(): Observable<any[]> {
        let restaurants: any[] = []
        if (localStorage.getItem('restaurants')) {
            restaurants = JSON.parse(localStorage.getItem('restaurants')!)
        }
        return of(restaurants)
    }

    getUser(): Observable<any[]> {
        let myUser: any[] = []
        if (localStorage.getItem('user')) {
            myUser = JSON.parse(localStorage.getItem('user')!)
        }
        return of(myUser)
    }
}