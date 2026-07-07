# Resource 10

resource "aws_instance" "resource_10" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-10"
  }
}
