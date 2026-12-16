using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Studio.Models.Agreements;
using MusicJam.Studio.Services.AgreementsService;
using Shared.Errors;

namespace MusicJam.Studio.Controllers;

[ApiController]
[Route("/api/agreements")]
[AllowAnonymous]
public class AgreementsController(
    IAgreementsService agreementsService,
    IApiErrorFactory<IAgreementsService.AgreementError> apiErrorFactory)
    : ControllerBase
{
    [HttpGet("privacy-policy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<string>> GetPrivacyPolicyContent()
    {
        var privacyPolicyResult = await agreementsService.GetLatestByType(AgreementType.PrivacyPolicy);
        if (privacyPolicyResult.TryGetFault(out var privacyPolicyError, out var privacyPolicy))
        {
            return ErrorResponse(privacyPolicyError);
        }

        return privacyPolicy.Content;
    }

    [HttpGet("terms")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<string>> GetTermsContent()
    {
        var termsResult = await agreementsService.GetLatestByType(AgreementType.Terms);
        if (termsResult.TryGetFault(out var termsError, out var terms))
        {
            return ErrorResponse(termsError);
        }

        return terms.Content;
    }

    private ActionResult ErrorResponse(IAgreementsService.AgreementError error)
    {
        return error switch
        {
            IAgreementsService.AgreementError.AgreementNotFound => apiErrorFactory.NotFound(error),
            IAgreementsService.AgreementError.SomeAgreementsNotAccepted => apiErrorFactory.Conflict(error),
            IAgreementsService.AgreementError.ActiveUserAgreementAcceptanceNotFound => apiErrorFactory.NotFound(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}
