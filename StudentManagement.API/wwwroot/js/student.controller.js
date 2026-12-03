angular.module('studentApp').controller('StudentController',function($scope,auth,records){
 $scope.session=auth.session(); if(!$scope.session){location.href='/';return;} $scope.teacher=$scope.session.role==='Teacher'; $scope.form={}; $scope.rows=[];
 $scope.logout=function(){auth.logout();location.href='/';};
 function fail(e){$scope.error=e.data?.message || e.data?.title || 'Request failed ('+e.status+')';if(e.status===401)$scope.logout();}
 $scope.load=function(){records.list('Students').then(r=>$scope.rows=r.data,fail);};
 $scope.edit=function(row){$scope.form=angular.copy(row);$scope.form.dateOfBirth=new Date(row.dateOfBirth.slice(0,10)+'T00:00:00');};
 $scope.reset=function(){$scope.form={};};
 $scope.save=function(){var d=angular.copy($scope.form);var id=d.studentId;var date=d.dateOfBirth;d.dateOfBirth=date.getFullYear()+'-'+String(date.getMonth()+1).padStart(2,'0')+'-'+String(date.getDate()).padStart(2,'0');$scope.error='';(id?records.update('Students',id,d):records.create('Students',d)).then(function(){$scope.reset();$scope.load();},fail);};
 $scope.remove=function(row){if(confirm('Delete '+row.fullName+'?'))records.remove('Students',row.studentId).then($scope.load,fail);};$scope.load();
});