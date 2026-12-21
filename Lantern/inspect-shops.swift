import Foundation
import CoreGraphics
import ImageIO
let root = URL(fileURLWithPath:CommandLine.arguments[1])
let canvas = CGContext(data:nil,width:960,height:368,bitsPerComponent:8,bytesPerRow:3840,space:CGColorSpaceCreateDeviceRGB(),bitmapInfo:CGImageAlphaInfo.noneSkipLast.rawValue)!
canvas.interpolationQuality = .none
for (index,path) in CommandLine.arguments.dropFirst(2).enumerated() {
    let source = CGImageSourceCreateWithURL(URL(fileURLWithPath:path) as CFURL,nil)!
    let street = CGImageSourceCreateImageAtIndex(source,0,nil)!
    precondition(street.width==480 && street.height==270)
    let shop = street.cropping(to:CGRect(x:342,y:88,width:120,height:92))!
    canvas.draw(shop,in:CGRect(x:index*480,y:0,width:480,height:368))
}
let output=CGImageDestinationCreateWithURL(root.appendingPathComponent("Apothecary.png") as CFURL,"public.png" as CFString,1,nil)!
CGImageDestinationAddImage(output,canvas.makeImage()!,nil)
precondition(CGImageDestinationFinalize(output))
