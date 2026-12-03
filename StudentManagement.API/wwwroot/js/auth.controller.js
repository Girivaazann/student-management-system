angular.module('studentApp').controller('AuthController', function($scope,auth) {
 $scope.form={}; $scope.registering=false;
 $scope.submit=function(){ $scope.error=''; $scope.busy=true; var data=angular.copy($scope.form); if(data.dateOfBirth) data.dateOfBirth=momentDate(data.dateOfBirth); ($scope.registering?auth.register(data):auth.login(data)).then(function(r){ if($scope.registering){$scope.registering=false;$scope.form={};$scope.notice='Registration successful. Sign in.';}else{auth.save(r.data);location.href='/dashboard.html';}},function(e){$scope.error=e.data?.message || e.data?.title || 'Request failed';}).finally(function(){$scope.busy=false;}); };
 function momentDate(d){return d.getFullYear()+'-'+String(d.getMonth()+1).padStart(2,'0')+'-'+String(d.getDate()).padStart(2,'0');}
});