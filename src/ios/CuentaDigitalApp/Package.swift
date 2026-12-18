// swift-tools-version: 5.9
import PackageDescription

let package = Package(
    name: "CuentaDigitalApp",
    platforms: [.iOS(.v16), .macOS(.v13)],
    products: [
        .library(name: "CuentaDigitalAppCore", targets: ["CuentaDigitalAppCore"]),
    ],
    targets: [
        .target(name: "CuentaDigitalAppCore", path: "Sources/CuentaDigitalAppCore"),
        .executableTarget(name: "CuentaDigitalApp", dependencies: ["CuentaDigitalAppCore"], path: "Sources/CuentaDigitalApp"),
    ]
)
