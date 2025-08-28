using Domain.Models.Entities;

namespace Application.Formatting;

public static class DocumentDataFormatter
{
    public static string FormatPassport(Passport passport)
    {
        if (passport == null) return "❌ Passport data not found.";

        return $"""
                📄 Passport Information:

                👤 First Name: {passport.GivenNames}
                👤 Last Name: {passport.Surname}
                📆 Date of Birth: {passport.DateOfBirth}
                🏙️ Place of Birth: {passport.PlaceOfBirth}
                🚻 Gender: {passport.Gender}
                🆔 Passport Number: {passport.IdNumber}
                🌍 Country Code: {passport.CountryCode}
                🗓️ Date of Issue: {passport.DateOfIssue}
                ⏳ Expiry Date: {passport.ExpiryDate}
                """;
    }

    public static string FormatVRC(VRC vrc)
    {
        if (vrc == null) return "❌ Vehicle registration data not found.";

        return $"""
                🚗 Vehicle Information:

                👤 Owner: {vrc.FullName}
                🏭 Manufacture Date: {vrc.ManufactureDate}
                🔧 VIN: {vrc.VIN}
                """;
    }
}