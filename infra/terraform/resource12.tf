# Resource 12

resource "aws_instance" "resource_12" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-12"
  }
}
