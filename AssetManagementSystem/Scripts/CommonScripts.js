
$(function () {
    //Initialize Select2 Elements
    $('.select2').select2()

    //Initialize Select2 Elements
    $('.select2bs4').select2({
        theme: 'bootstrap4'
    })

    //Datemask dd/mm/yyyy
    $('#datemask').inputmask('dd/mm/yyyy', { 'placeholder': 'dd/mm/yyyy' })
    //Datemask2 mm/dd/yyyy
    $('#datemask2').inputmask('mm/dd/yyyy', { 'placeholder': 'mm/dd/yyyy' })
    $('#FlkNumberAssign').inputmask("AAA-AA-AAA-AAA", { "placeholder": "LLL-LL-LLL-LLL" });
    $('#binName').inputmask("A99-A9-99", { "placeholder": "LNN-LN-NN" });

    //Money Euro
    $('[data-mask]').inputmask()

    //Date picker
    $('#reservationdate').datetimepicker({
        format: 'L'
    });
    //Date picker
    $('#reservationdateTo').datetimepicker({
        format: 'L'
    });

    //Date and time picker
    $('#reservationdatetime').datetimepicker({ icons: { time: 'far fa-clock' } });

    //Date range picker
    $('#reservation').daterangepicker()
    //Date range picker with time picker
    $('#reservationtime').daterangepicker({
        timePicker: true,
        timePickerIncrement: 30,
        locale: {
            format: 'MM/DD/YYYY hh:mm A'
        }
    })
    //Date range as a button
    $('#daterange-btn').daterangepicker(
      {
          ranges: {
              'Today': [moment(), moment()],
              'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
              'Last 7 Days': [moment().subtract(6, 'days'), moment()],
              'Last 30 Days': [moment().subtract(29, 'days'), moment()],
              'This Month': [moment().startOf('month'), moment().endOf('month')],
              'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
          },
          startDate: moment().subtract(29, 'days'),
          endDate: moment()
      },
      function (start, end) {
          $('#reportrange span').html(start.format('MMMM D, YYYY') + ' - ' + end.format('MMMM D, YYYY'))
      }
    )

    //Timepicker
    $('#timepicker').datetimepicker({
        format: 'LT'
    })

    //Bootstrap Duallistbox
    $('.duallistbox').bootstrapDualListbox()

    //Colorpicker
    $('.my-colorpicker1').colorpicker()
    //color picker with addon
    $('.my-colorpicker2').colorpicker()

    $('.my-colorpicker2').on('colorpickerChange', function (event) {
        $('.my-colorpicker2 .fa-square').css('color', event.color.toString());
    })

    $("input[data-bootstrap-switch]").each(function () {
        $(this).bootstrapSwitch('state', $(this).prop('checked'));
    })

})

$(function () {
    $("#example1").DataTable({
        "responsive": true, "lengthChange": false, "autoWidth": false,
        "buttons": ["copy", "csv", "excel", "pdf", "print", "colvis"]
    }).buttons().container().appendTo('#example1_wrapper .col-md-6:eq(0)');
    $('#example2').DataTable({
        "paging": true,
        "lengthChange": true,
        "searching": true,
        "ordering": true,
        "info": true,
        "autoWidth": false,
        "responsive": true,
    });
});
$(function () {
    bsCustomFileInput.init();
});
$(function () {
    $('#selectAll').click(function () {
        debugger;
        if (this.checked) {
            $(".checkboxes").prop("checked", true);
        } else {
            $(".checkboxes").prop("checked", false);
        }
    });
});
$("#btn-search").click(function () {
    $("#lblResultMsg").html("");
    $("#lbl-name").html("");
    var id = $("#search").val()
    $('input[type=checkbox]').prop('checked', false);
    debugger;
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "SearchForEmp",

        data: "{'ID':'" + id + "'}",
        success: function (data) {

            //if (data.length>0) {
            $("#lbl-name").html(data.EmployeeName)
            if (data.RoleName != 'Admin') {
                for (var i = 0; i < data.Menuss.length; i++) {
                    $("#menu_" + data.Menuss[i].MenuId).prop("checked", true);
                }
                $('#btn-submit').prop('disabled', false);

            } else {
                alert("admin");
                $('#btn-submit').prop('disabled', true);
            }
            //}else
            //{
            //    $("#lblResultMsg").html("This ID IS NOT Crate in WMS:" + id);

            //    $('#btn-submit').prop('disabled', true);
            //}
        }, error: function (data) {
            $("#lblResultMsg").html(id + " User not EXISTS !!!!");

            $('#btn-submit').prop('disabled', true);
        }

    })

});

$(document).ready(function () {
    $('.product-image-thumb').on('click', function () {
        var $image_element = $(this).find('img')
        $('.product-image').prop('src', $image_element.attr('src'))
        $('.product-image-thumb.active').removeClass('active')
        $(this).addClass('active')
    })
})

function ddlCategoryChanged() {
    debugger;
    var CategoryId = $('#CategoryId').val();
    var ShiftId = $('#ShiftId').val();
    if (CategoryId != '' && ShiftId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetReportToByCategory",
            data: "{'categoryId':'" + CategoryId + "','shiftId':'" + ShiftId + "'}",
            success: function (data) {
                var $dropdown = $("#ReportingId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select ReportingTo"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.Id).text(this.EmployeeName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert("Please select Shift");
    }

}


function ddlModuleChanged() {
    debugger;
    var ModuleId = $('#Module').val();
    // var ShiftId = $('#ShiftId').val();
    if (ModuleId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetStagesById",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#Stage");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Stage"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StageId).text(this.StageName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert("Please select Module");
    }


}
// For the ARR Exam 
function ddlModulesChanged() {
    debugger;
    var ModuleId = $('#ModuleId').val();

    if (ModuleId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetStagesById",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#StageId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Stage"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StageId).text(this.StageName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert("Please select Module");
    }


}













function ddlQuestionChanged() {
    debugger;
    var ExamId = $('#ExamId').val();
    if (ExamId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetQuestionByExam",
            data: "{'ExamId':'" + ExamId + "'}",
            success: function (data) {
                var $dropdown = $("#QuestionId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Question"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.QuestionId).text(this.QuestionText));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Question');
    }

}

function ddlAnswerChanged() {
    debugger;
    var QuestionId = $('#QuestionId').val();
    if (QuestionId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetAnswerByQuestion",
            data: "{'QuestionId':'" + QuestionId + "'}",
            success: function (data) {
                var $dropdown = $("#AnswerId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Answer"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.AnswerId).text(this.AnswerText));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Answer');
    }

}




function ddlChoiceChanged() {
    debugger;
    var QuestionId = $('#QuestionId').val();
    if (QuestionId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/TeamEmployee/GetChoiceByQuestionId",
            data: "{'QuestionId':'" + QuestionId + "'}",
            success: function (data) {
                var $dropdown = $("#AnswerId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Choice"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.ChoiceId).text(this.ChoiceText));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}


function ddlUsageTypeByProjectChanged() {
    debugger;
    var ProjectId = $('#ProjectId').val();
    if (ProjectId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetUsageTypeByProject",
            data: "{'ProjectId':'" + ProjectId + "'}",
            success: function (data) {
                var $dropdown = $("#UsageId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Usage Type--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.UsageId).text(this.Type));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlMeterailByProjectChanged() {
    debugger;
    var ProjectId = $('#ProjectId').val();
    if (ProjectId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetMeterailByProject",
            data: "{'ProjectId':'" + ProjectId + "'}",
            success: function (data) {
                var $dropdown = $("#MaterialId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Material--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.MaterialId).text(this.Material + " - " + this.Vendor));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlModelNoByProject() {
    debugger;
    var ProjectId = $('#ProjectId').val();
    if (ProjectId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetModelByProject",
            data: "{'ProjectId':'" + ProjectId + "'}",
            success: function (data) {
                var $dropdown = $("#ModelId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Model--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.ModelId).text(this.Model));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}


function ddlSubRackByRack() {
    debugger;
    var RackId = $('#RackId').val();
    if (RackId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetSubRackByRack",
            data: "{'RackId':'" + RackId + "'}",
            success: function (data) {
                var $dropdown = $("#RackSubId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select SubRack--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.RackSubId).text(this.SubRack));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlStagesByRack() {
    debugger;
    var RackId = $('#RackId').val();
    if (RackId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetStagesByRack",
            data: "{'RackId':'" + RackId + "'}",
            success: function (data) {
                var $dropdown = $("#StageId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Stage--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StageId).text(this.Stage));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlRackByLine() {
    debugger;
    var LineId = $('#LineId').val();
    if (LineId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetRackByLine",
            data: "{'LineId':'" + LineId + "'}",
            success: function (data) {
                var $dropdown = $("#RackId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Rack--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.RackId).text(this.Rack));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlRackByLineReport() {
    debugger;
    var LineId = $('#LineId').val();
    if (LineId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Reports/GetRackByLine",
            data: "{'LineId':'" + LineId + "'}",
            success: function (data) {
                var $dropdown = $("#RackId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Rack--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.RackId).text(this.Rack));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlGetModuleByLine() {
    debugger;
    var LineId = $('#LineId').val();
    if (LineId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetModuleByLine",
            data: "{'LineId':'" + LineId + "'}",
            success: function (data) {
                var $dropdown = $("#ModuleId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Module--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.ModuleId).text(this.ModuleName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlGetStageByModule() {
    debugger;
    var ModuleId = $('#ModuleId').val();
    if (ModuleId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetStageByModule",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#StageId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Stage--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StageId).text(this.StageName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

function ddlGetStageByModuleForReport() {
    debugger;
    var ModuleId = $('#ModuleId').val();
    if (ModuleId != '') {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Reports/GetStageByModule",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#StageId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("--select Stage--"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StageId).text(this.StageName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }

        })
    } else {
        alert('Not Selected Choice');
    }
}

//function ddlModuleChangedForReport() {
//    debugger;
//    var SectionId = $('#SectionId').val();
//    if (SectionId != '') {
//        $.ajax({
//            type: "POST",
//            contentType: "application/json; charset=utf-8",
//            url: "/Master/GetModuleBySection",
//            data: "{'SectionId':'" + SectionId + "'}",
//            success: function (data) {
//                var $dropdown = $("#ModuleId");
//                $dropdown.empty();
//                $dropdown.eq(0).append($("<option></option>").val("").text("Select Module"));
//                $.each(JSON.parse(data), function () {
//                    $dropdown.append($("<option/>").val(this.ModuleId).text(this.ModuleName));
//                });
//            },
//            error: function () {
//                alert('Get Locations Error');
//            }
//        })
//    } else {
//        alert('Not Selected Section');
//    }
//}

//function ddlStationChangedForReport() {
//    debugger;
//    var ModuleId = $('#ModuleId').val();
//    if (ModuleId != '') {
//        $.ajax({
//            type: "POST",
//            contentType: "application/json; charset=utf-8",
//            url: "/Master/GetStationByModule",
//            data: "{'ModuleId':'" + ModuleId + "'}",
//            success: function (data) {
//                var $dropdown = $("#StationId");
//                $dropdown.empty();
//                $dropdown.eq(0).append($("<option></option>").val("").text("Select Station"));
//                $.each(JSON.parse(data), function () {
//                    $dropdown.append($("<option />").val(this.StationId).text(this.StationName));
//                });
//            },
//            error: function () {
//                alert('Get Locations Error');
//            }
//        })
//    } else {
//        alert('Not Selected Module');
//    }

//}

//function ddlCategoryChangedForReport() {
//    debugger;
//    var StationId = $('#StationId').val();
//    if (StationId != '') {
//        $.ajax({
//            type: "POST",
//            contentType: "application/json; charset=utf-8",
//            url: "/Master/GetCategoryByStation",
//            data: "{'StationId':'" + StationId + "'}",
//            success: function (data) {
//                var $dropdown = $("#CategoryId");
//                $dropdown.empty();
//                $dropdown.eq(0).append($("<option></option>").val("").text("Select Category"));
//                $.each(JSON.parse(data), function () {
//                    $dropdown.append($("<option />").val(this.CategoryId).text(this.CategoryName));
//                });
//            },
//            error: function () {
//                alert('Get Locations Error');
//            }
//        })
//    } else {
//        alert('Not Selected Station');
//    }

//}

function ddlModuleChanged() {
    
    var SectionId = $('#SectionId').val();
    if (SectionId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetModuleBySection",
            data: "{'SectionId':'" + SectionId + "'}",
            success: function (data) {
                var $dropdown = $("#ModuleId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Module"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option/>").val(this.ModuleId).text(this.ModuleName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }
        })
    } else {
        alert('Not Selected Section');
    }
}


function ddlStationChanged() {
    debugger;
    var ModuleId = $('#ModuleId').val();
    if (ModuleId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetStationByModule",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#StationId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Station"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StationId).text(this.StationName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }
        })
    } else {
        alert('Not Selected Module');
    }

}


function ddlCategoryChanged() {
    debugger;
    var StationId = $('#StationId').val();
    if (StationId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Master/GetCategoryByStation",
            data: "{'StationId':'" + StationId + "'}",
            success: function (data) {
                var $dropdown = $("#CategoryId");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Category"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.CategoryId).text(this.CategoryName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }
        })
    } else {
        alert('Not Selected Station');
    }

}


function ddlModuleChangedForReport() {
    debugger;
    var SectionId = $('#SectionId2').val();
    if (SectionId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Reports/GetModuleBySectionForThird",
            data: "{'SectionId':'" + SectionId + "'}",
            success: function (data) {
                var $dropdown = $("#ModuleId2"); // âœ… FIXED: target correct Teritory dropdown
                $dropdown.empty();
                $dropdown.append($("<option></option>").val("").text("Select Module"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option/>").val(this.ModuleId).text(this.ModuleName));
                });
            },
            error: function () {
                alert('Get Modules Error');
            }
        });
    } else {
        alert('Section not selected');
    }
}

function ddlStationChangedForReport() {
    debugger;
    var ModuleId = $('#ModuleId2').val();
    if (ModuleId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Reports/GetStationByModuleForThird",
            data: "{'ModuleId':'" + ModuleId + "'}",
            success: function (data) {
                var $dropdown = $("#StationId2");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Station"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.StationId).text(this.StationName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }
        })
    } else {
        alert('Not Selected Module');
    }

}

function ddlCategoryChangedForReport() {
    debugger;
    var StationId = $('#StationId2').val();
    if (StationId != '') {
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "/Reports/GetCategoryByStationForThird",
            data: "{'StationId':'" + StationId + "'}",
            success: function (data) {
                var $dropdown = $("#CategoryId2");
                $dropdown.empty();
                $dropdown.eq(0).append($("<option></option>").val("").text("Select Category"));
                $.each(JSON.parse(data), function () {
                    $dropdown.append($("<option />").val(this.CategoryId).text(this.CategoryName));
                });
            },
            error: function () {
                alert('Get Locations Error');
            }
        })
    } else {
        alert('Not Selected Station');
    }

}




// BS-Stepper Init
//document.addEventListener('DOMContentLoaded', function () {
//    window.stepper = new Stepper(document.querySelector('.bs-stepper'))
//})

//// DropzoneJS Demo Code Start
//Dropzone.autoDiscover = false

//// Get the template HTML and remove it from the doumenthe template HTML and remove it from the doument
//var previewNode = document.querySelector("#template")
//previewNode.id = ""
//var previewTemplate = previewNode.parentNode.innerHTML
//previewNode.parentNode.removeChild(previewNode)

//var myDropzone = new Dropzone(document.body, { // Make the whole body a dropzone
//    url: "/target-url", // Set the url
//    thumbnailWidth: 80,
//    thumbnailHeight: 80,
//    parallelUploads: 20,
//    previewTemplate: previewTemplate,
//    autoQueue: false, // Make sure the files aren't queued until manually added
//    previewsContainer: "#previews", // Define the container to display the previews
//    clickable: ".fileinput-button" // Define the element that should be used as click trigger to select files.
//})

//myDropzone.on("addedfile", function(file) {
//    // Hookup the start button
//    file.previewElement.querySelector(".start").onclick = function() { myDropzone.enqueueFile(file) }
//})

//// Update the total progress bar
//myDropzone.on("totaluploadprogress", function(progress) {
//    document.querySelector("#total-progress .progress-bar").style.width = progress + "%"
//})

//myDropzone.on("sending", function(file) {
//    // Show the total progress bar when upload starts
//    document.querySelector("#total-progress").style.opacity = "1"
//    // And disable the start button
//    file.previewElement.querySelector(".start").setAttribute("disabled", "disabled")
//})

//// Hide the total progress bar when nothing's uploading anymore
//myDropzone.on("queuecomplete", function(progress) {
//    document.querySelector("#total-progress").style.opacity = "0"
//})

//// Setup the buttons for all transfers
//// The "add files" button doesn't need to be setup because the config
//// `clickable` has already been specified.
//document.querySelector("#actions .start").onclick = function() {
//    myDropzone.enqueueFiles(myDropzone.getFilesWithStatus(Dropzone.ADDED))
//}
//document.querySelector("#actions .cancel").onclick = function() {
//    myDropzone.removeAllFiles(true)
//}
//// DropzoneJS Demo Code End
