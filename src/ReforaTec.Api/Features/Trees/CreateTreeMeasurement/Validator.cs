using FluentValidation;

namespace ReforaTec.Api.Features.Trees.CreateTreeMeasurement;

internal sealed class Validator : AbstractValidator<Request>
{
    public Validator()
    {
        RuleFor(request => request.HeightCentimeters)
            .GreaterThan(0);

        RuleFor(request => request.DeviceCapturedAt)
            .LessThanOrEqualTo(_ => DateTimeOffset.UtcNow.AddMinutes(5))
            .WithMessage("'{PropertyName}' cannot be in the future.");

        RuleFor(request => request.PhotoUrl)
            .MaximumLength(2048)
            .Must(IsValidHttpUrl)
            .WithMessage("'{PropertyName}' must be a valid HTTP or HTTPS URL.")
            .When(request => !string.IsNullOrWhiteSpace(request.PhotoUrl));
    }

    private static bool IsValidHttpUrl(string? photoUrl)
    {
        if (!Uri.TryCreate(photoUrl?.Trim(), UriKind.Absolute, out var parsedUri))
        {
            return false;
        }

        return parsedUri.Scheme == Uri.UriSchemeHttp || parsedUri.Scheme == Uri.UriSchemeHttps;
    }
}
