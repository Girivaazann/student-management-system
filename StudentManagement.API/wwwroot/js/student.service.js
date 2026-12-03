angular.module('studentApp').factory('records', function($http,auth) {
 function request(method,path,data) { return $http({method:method,url:'/api/'+path,data:data,headers:{Authorization:'Bearer '+auth.session().token}}); }
 return {list: path => request('GET',path), create:(path,data)=>request('POST',path,data), update:(path,id,data)=>request('PUT',path+'/'+id,data), remove:(path,id)=>request('DELETE',path+'/'+id)};
});