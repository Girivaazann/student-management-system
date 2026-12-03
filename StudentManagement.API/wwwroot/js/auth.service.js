angular.module('studentApp').factory('auth', function($http) {
 return { login: data => $http.post('/api/Auth/login',data), register: data => $http.post('/api/Auth/register',data), session: () => JSON.parse(sessionStorage.getItem('session') || 'null'), save: data => sessionStorage.setItem('session',JSON.stringify(data)), logout: () => sessionStorage.removeItem('session') };
});