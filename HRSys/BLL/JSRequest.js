function GetRequestList()
{
    var Dep = document.getElementById("Department_Id");
    var DepId = Dep.value;
    var ApplicationList = $.getJSON("../Requests/GetApplicationByDepId/" + DepId);
    ApplicationList.done(function (data) {

        var html = ' <select class="form-control" id="ddlRequest" name="ddlRequest" required ><option value="">--Select--</option>';

        $.each(data, function (id,items) {
            html += '<option  value="' + items.ApplicationId + ' " >' + items.ApplicationName + '</option>'
        });
       
        html += '</select>';
        $("#DivRequest").empty();
        $("#DivRequest").append(html);
    });


}
function GetRequestApplication()
{
    var application = document.getElementById("ddlRequest");
    
    var applicationId = application.options[application.selectedIndex].value;
    if(applicationId !=null)
    {
       // window.location.assign("../Requests/RequestForm/" + applicationId);

       // window.location.replace("../Requests/RequestForm/" + applicationId);
       /// window.location.replace = "../Requests/RequestForm/" + applicationId;
    }
   // AppRequestPage(applicationId);

}

function AppRequestPage(AppId)
{

    var Url = "../Requests/RequestForm/" + AppId;
   var Appliction= $.getJSON(Url);
   Appliction.done(function (data) {

           var html = ''

        
       $.each(data, function (i, company) {
           html +=
'<div class="form-group"><label class="col-md-4 control-label">'+company.Column_Name_Value+'</label><div class="col-md-4 selectContainer"><div class="input-group"><span class="input-group-addon"><i class="glyphicon glyphicon-cog"></i></span>'
           +
            (company.Tools_Id !=1 ?'' :' <input type="text"  class="form-control" required />')
          
           +
   '</div></div></div>'
       });




       $('#dvApplication').empty();
       $('#dvApplication').append(html);


   });
 


}
function LoadSharedTable(SharedTableId) {
    var ShareId = SharedTableId;
    var DropData = $.getJSON("../Requests/GetSharedTable/" + SharedTableId);
    DropData.done(

        function (data) {
            var html = '<option value="" >--Select--</option>';
            $.each(data, function (i, DropD) {
                var tes = DropD.Drop_Name;
                html += '<option  value="' + DropD.Drop_Id + ' " >' + DropD.Drop_Name + '</option>'
            }

            );
            //html += '</select>';
            var Div = "#" + ShareId;
            $(Div).empty();
            $(Div).append(html);


        }


        );

}

