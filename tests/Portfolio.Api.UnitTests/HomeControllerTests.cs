using System.Diagnostics;
using api.Controllers;
using api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Api.UnitTests;

public class HomeControllerTests
{
    [Test]
    public void IndexReturnsView()
    {
        var result = CreateController().Index();

        Assert.That(result, Is.TypeOf<ViewResult>());
    }

    [Test]
    public void PrivacyReturnsView()
    {
        var result = CreateController().Privacy();

        Assert.That(result, Is.TypeOf<ViewResult>());
    }

    [Test]
    public void ErrorUsesTraceIdentifierWhenThereIsNoCurrentActivity()
    {
        var previousActivity = Activity.Current;
        Activity.Current = null;

        try
        {
            var result = (ViewResult)CreateController().Error();
            var model = (ErrorViewModel)result.Model!;

            Assert.That(model.RequestId, Is.EqualTo("trace-id"));
        }
        finally
        {
            Activity.Current = previousActivity;
        }
    }

    [Test]
    public void ErrorUsesCurrentActivityIdWhenAvailable()
    {
        var previousActivity = Activity.Current;

        try
        {
            using var activity = new Activity("home-controller-test");
            activity.Start();

            var result = (ViewResult)CreateController().Error();
            var model = (ErrorViewModel)result.Model!;

            Assert.That(activity.Id, Is.Not.Null);
            Assert.That(model.RequestId, Is.EqualTo(activity.Id));
        }
        finally
        {
            Activity.Current = previousActivity;
        }
    }

    private static HomeController CreateController()
    {
        var httpContext = new DefaultHttpContext
        {
            TraceIdentifier = "trace-id"
        };

        return new HomeController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
    }
}
