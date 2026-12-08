function Get-ReleaseVersion {
    [CmdletBinding()]
    param([Parameter(Mandatory)][string]$ProjectPath)
    [xml]$document = Get-Content -LiteralPath $ProjectPath -Raw -Encoding UTF8
    $values = @{}
    foreach ($name in @('Version', 'FileVersion')) {
        $nodes = @($document.SelectNodes("/Project/PropertyGroup/$name"))
        if ($nodes.Count -ne 1) { throw "Exactly one explicit $name is required." }
        $node = $nodes[0]
        if ($node.HasAttribute('Condition') -or $node.ParentNode.HasAttribute('Condition')) {
            throw "Conditional $name is not an unambiguous release version."
        }
        $values[$name] = $node.InnerText
    }
    $version = $values.Version
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Unsupported release version: $version" }
    $fileVersion = $values.FileVersion
    if ($fileVersion -notmatch ('^' + [regex]::Escape($version) + '\.\d+$')) {
        throw "File version does not match release version: $fileVersion"
    }
    [pscustomobject]@{ Version = $version; FileVersion = $fileVersion }
}
